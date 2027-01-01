namespace TiendaApi.Api.Results;

/// <summary>
///     Resultado de una operación: un valor <typeparamref name="T"/> o un error
///     <typeparamref name="E"/>, nunca ambos. Union type nativo de C# 15
///     (UD02 §7.5), sin librerías externas.
///     🎓 <b>Creación</b>: no hay fábricas ni helpers — conversión implícita
///     desde cada caso: en un servicio simplemente devuelves el valor
///     (<c>return producto;</c>) o el error (<c>return ProductoError.X();</c>).
///     🎓 <b>Consumo</b>: <c>switch</c> expresión con un brazo por tipo; la
///     exhaustividad la comprueba el compilador (CS8509 — error con
///     <c>TreatWarningsAsErrors</c>). Un error nuevo obliga a repasar todos los
///     switches del proyecto.
///     🎓 <b>Operaciones sin valor de retorno</b> (Delete, Update, vistas…):
///     se reutiliza este mismo union con <c>bool</c> como caso de éxito —
///     <see cref="Result{T, E}"/> con <c>T</c> = <c>bool</c>: el éxito es
///     <c>true</c> y el error se devuelve como error. ⚠️ <c>false</c> NO es un
///     error: significa «operación completada, resultado negativo» (p. ej.
///     «no existía»).
/// </summary>
public union Result<T, E>(T, E);
