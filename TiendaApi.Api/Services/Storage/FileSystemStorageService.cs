using CSharpFunctionalExtensions;
using TiendaApi.Api.Errors;
using TiendaApi.Api.Errors.StorageErrors;
using Path = System.IO.Path;

namespace TiendaApi.Api.Services.Storage;

/// <summary>
///     Implementación de IStorageService que almacena ficheiros en el sistema de archivos local.
///     Los ficheiros se guardan en wwwroot/{Storage:UploadPath}/{folder} para acceso web directo.
///     Por defecto: wwwroot/uploads/{folder} (configurable).
/// </summary>
public class FileSystemStorageService : IStorageService {
    private readonly string[] _allowedContentTypes;
    private readonly string[] _allowedExtensions;
    private readonly ILogger<FileSystemStorageService> _logger;
    private readonly long _maxFileSize;
    private readonly string _rootPath;
    private readonly string _uploadPath;

    /// <summary>
    ///     Crea una instancia del servicio de almacenamiento en disco local.
    ///     Inicializa la configuración de rutas y límites y asegura que el directorio de subidas exista.
    /// </summary>
    /// <param name="configuration">Configuración de la aplicación.</param>
    /// <param name="logger">Logger de la aplicación.</param>
    /// <param name="env">Entorno web (provee la ruta de wwwroot).</param>
    public FileSystemStorageService(IConfiguration configuration, ILogger<FileSystemStorageService> logger,
        IWebHostEnvironment env) {
        _logger = logger;

        // Configuración desde appsettings.json (ruta relativa a wwwroot)
        _uploadPath = configuration["Storage:UploadPath"] ?? "uploads";
        _maxFileSize = configuration.GetValue<long>("Storage:MaxFileSize", 5 * 1024 * 1024);
        _allowedExtensions = configuration.GetSection("Storage:AllowedExtensions").Get<string[]>()
                             ?? [".jpg", ".jpeg", ".png", ".gif"];
        _allowedContentTypes = configuration.GetSection("Storage:AllowedContentTypes").Get<string[]>()
                               ?? ["image/jpeg", "image/png", "image/gif"];

        // Ruta absoluta: usar WebHostEnvironment.WebRootPath (apunta a wwwroot)
        _rootPath = Path.Combine(env.WebRootPath, _uploadPath);

        // Crear directorio si no existe
        if (!Directory.Exists(_rootPath)) {
            Directory.CreateDirectory(_rootPath);
        }

        _logger.LogInformation("Storage service inicializado en: {Path}", _rootPath);
    }

    /// <summary>
    ///     Valida y guarda un fichero subido en la carpeta indicada, devolviendo su ruta relativa.
    /// </summary>
    /// <param name="file">Fichero subido por el cliente.</param>
    /// <param name="folder">Carpeta de destino dentro del almacén.</param>
    public Task<Result<string, DomainError>> SaveFileAsync(IFormFile file, string folder) {
        UnitResult<DomainError> validation = ValidateFile(file);
        if (validation.IsFailure) {
            return Task.FromResult(Result.Failure<string, DomainError>(validation.Error));
        }

        try {
            // Generar nombre único
            string filename = GenerateUniqueFilename(file.FileName);

            // Crear directorio destino
            string folderPath = Path.Combine(_rootPath, folder);
            Directory.CreateDirectory(folderPath);

            // Guardar ficheiro
            string filePath = Path.Combine(folderPath, filename);
            string relativePath = GetRelativePath(filename, folder);

            using var stream = new FileStream(filePath, FileMode.Create);
            file.CopyTo(stream);

            _logger.LogInformation("Archivo guardado: {Path}", relativePath);

            return Task.FromResult(Result.Success<string, DomainError>(relativePath));
        } catch (Exception ex) {
            _logger.LogError(ex, "Error guardando archivo");
            return Task.FromResult(Result.Failure<string, DomainError>(
                StorageError.ErrorGuardando()));
        }
    }

    /// <summary>
    ///     Elimina del disco el fichero indicado si existe.
    /// </summary>
    /// <param name="filename">Ruta relativa o nombre del fichero a eliminar.</param>
    public Task<Result<bool, DomainError>> DeleteFileAsync(string filename) {
        if (string.IsNullOrEmpty(filename)) {
            return Task.FromResult(Result.Success<bool, DomainError>(true));
        }

        try {
            string fullPath = GetFullPath(filename);

            if (File.Exists(fullPath)) {
                File.Delete(fullPath);
                _logger.LogInformation("Archivo eliminado: {Filename}", filename);
            }

            return Task.FromResult(Result.Success<bool, DomainError>(true));
        } catch (Exception ex) {
            _logger.LogError(ex, "Error eliminando archivo {Filename}", filename);
            return Task.FromResult(Result.Failure<bool, DomainError>(
                StorageError.ErrorEliminando()));
        }
    }

    /// <summary>
    ///     Indica si el fichero existe en el almacén.
    /// </summary>
    /// <param name="filename">Ruta relativa o nombre del fichero.</param>
    public bool FileExists(string filename) {
        if (string.IsNullOrEmpty(filename)) {
            return false;
        }

        string fullPath = GetFullPath(filename);
        return File.Exists(fullPath);
    }

    /// <summary>
    ///     Resuelve la ruta absoluta en disco de un fichero del almacén.
    /// </summary>
    /// <param name="filename">Ruta relativa o nombre del fichero.</param>
    public string GetFullPath(string filename) {
        if (string.IsNullOrEmpty(filename)) {
            return filename;
        }

        // Rutas absolutas de disco (C:\...) se devuelven tal cual. Las URLs del
        // almacén empiezan por '/' PERO no son rutas de disco: en Windows
        // Path.IsPathRooted("/images/...") es true, se devolvía la URL tal cual,
        // File.Exists miraba en la raíz del disco y el borrado era un no-op
        // silencioso (nunca se borró ningún fichero con URL del almacén).
        if (Path.IsPathRooted(filename) && !filename.StartsWith('/')) {
            return filename;
        }

        string cleanFilename = filename;
        string prefix = $"/{_uploadPath}/";

        if (filename.StartsWith("/storage/", StringComparison.OrdinalIgnoreCase)) {
            cleanFilename = filename["/storage/".Length..];
        } else if (filename.StartsWith("/storage", StringComparison.OrdinalIgnoreCase)) {
            cleanFilename = filename["/storage".Length..].TrimStart('/');
        } else if (filename.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) {
            cleanFilename = filename[prefix.Length..];
        } else if (filename.StartsWith('/')) {
            // Otra URL relativa del almacén (/uploads/..., /images/...): quita la
            // barra inicial para poder combinarla con la raíz.
            cleanFilename = filename.TrimStart('/');
        }

        return Path.Combine(_rootPath, cleanFilename);
    }

    /// <summary>
    ///     Construye la ruta relativa (URL) de un fichero dentro del almacén.
    /// </summary>
    /// <param name="filename">Nombre del fichero.</param>
    /// <param name="folder">Carpeta de destino (por defecto, productos).</param>
    public string GetRelativePath(string filename, string folder = "productos") {
        return $"/{_uploadPath}/{folder}/{filename}";
    }

    /// <summary>
    ///     Genera un nombre de ficheiro único usando timestamp y GUID.
    /// </summary>
    private static string GenerateUniqueFilename(string originalFilename) {
        string extension = Path.GetExtension(originalFilename).ToLowerInvariant();
        string timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
        string uniqueId = Guid.NewGuid().ToString("N")[..8];
        string sanitizedName = Path.GetFileNameWithoutExtension(originalFilename)
            .Replace(" ", "_")
            .Replace("-", "_");
        return $"{timestamp}_{uniqueId}_{sanitizedName}{extension}";
    }

    /// <summary>
    ///     Valida que el ficheiro cumpla con las restricciones configuradas.
    /// </summary>
    private UnitResult<DomainError> ValidateFile(IFormFile file) {
        if (file is null or { Length: 0 }) {
            return UnitResult.Failure<DomainError>(StorageError.ArchivoVacio());
        }

        if (file.Length > _maxFileSize) {
            return UnitResult.Failure<DomainError>(
                StorageError.ArchivoMuyGrande());
        }

        string extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!_allowedExtensions.Contains(extension)) {
            return UnitResult.Failure<DomainError>(
                StorageError.ExtensionNoPermitida());
        }

        string? contentType = file.ContentType?.ToLowerInvariant();
        if (contentType == null || !_allowedContentTypes.Any(ct => contentType.Contains(ct.Split('/')[1]))) {
            return UnitResult.Failure<DomainError>(
                StorageError.TipoContenidoNoPermitido());
        }

        string filename = Path.GetFileName(file.FileName);
        if (filename.Contains("..") || filename.Contains('/') || filename.Contains('\\')) {
            return UnitResult.Failure<DomainError>(StorageError.NombreArchivoInvalido());
        }

        return UnitResult.Success<DomainError>();
    }
}
