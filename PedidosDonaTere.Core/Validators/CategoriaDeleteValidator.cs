namespace PedidosDonaTere.Core.Validators;

public class CategoriaDeleteValidator
{
    public virtual ValidationResult IsValid(int id)
    {
        ValidationResult result = new();
        if (id <= 0)
        {
            result.Errors.Add("El id de la categoría es inválido");
        }
        return result;
    }
}
