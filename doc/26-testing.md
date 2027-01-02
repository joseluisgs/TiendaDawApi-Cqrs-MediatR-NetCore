# 24. Testing con NUnit

> **Este documento vive en el repo original.**
>
> La versión canónica de este tema está en
> [doc/24-testing.md](https://github.com/joseluisgs/TiendaDawApi-NetCore/blob/develop/doc/24-testing.md)
> del repositorio [TiendaDawApi-NetCore](https://github.com/joseluisgs/TiendaDawApi-NetCore).
>
> Este repo (variante con CQRS + MediatR) no mantiene una copia propia del
> contenido general: los endpoints, los datos y el comportamiento son los mismos,
> así que se documentan una sola vez. Aquí solo se conservan los documentos
> específicos de la arquitectura CQRS.

---

## 24.16. Tests de Result (ROP nativo)

El patrón Result de la serie es un **union type nativo de C# 15** (`public union Result<T, E>(T, E);`): el union **no tiene miembros** — no existen `.IsSuccess`, `.IsFailure`, `.Value` ni `.Error`. Los tests lo comprueban con pattern matching sobre el union + FluentAssertions, en tres recetas:

### R1 · Solo flag (éxito o error)

Cuando el test solo comprueba si la operación tuvo éxito o falló:

```csharp
// se esperaba éxito
(result is DomainError).Should().BeFalse("se esperaba éxito");

// se esperaba error
(result is DomainError).Should().BeTrue("se esperaba error");
```

### R2 · Éxito con valor

Para usar el valor devuelto se **extrae con un `switch`**: brazo de valor primero y brazo de error que lanza, para que un fallo sea ruidoso:

```csharp
var producto = result switch
{
    ProductoDto v => v,
    DomainError e => throw new InvalidOperationException($"Se esperaba éxito, llegó: {e.Message}")
};

producto.Id.Should().BeGreaterThan(0);
```

Cada `.Value` del código antiguo pasa a usar la variable extraída; si el `.Value` era argumento de otra llamada, la extracción va **antes** de la llamada.

### R3 · Error con tipo y mensaje

```csharp
if (result is not DomainError error)
    throw new InvalidOperationException("Se esperaba un error");

error.Should().BeOfType<NotFoundError>();
error.Message.Should().Contain("no encontrado");
```

### Nota · constraints de NUnit sobre union types

Las constraints de NUnit (`Is.TypeOf<T>()`, `Is.InstanceOf<T>()`, `Is.AssignableTo<T>()`) entienden los union types y prueban **el valor que el union contiene**: para aserciones de solo tipo sobre el resultado cabe en una línea `Assert.That(result, Is.TypeOf<NotFoundError>());`. En esta serie mantenemos el estilo FluentAssertions + pattern matching por **uniformidad** con el resto de aserciones, porque además comprobar el mensaje exige igualmente acceder al error.

### Reglas de oro

- Los mensajes `because` de las aserciones originales se conservan **literalmente**.
- En tests de controlador, `.Value`/`.Result` sobre `ActionResult<T>` son **ajenos** al union (ASP.NET) — no se tocan.
- También ajenos: `Regex.Match`, `Claim.Value`, `.Errors` de FluentValidation, `Unit.Value`, `XxxException.Error`.
- Cuando el código mapea errores a HTTP, el switch cubre las hojas de `DomainError` **sin rama `_`**.
