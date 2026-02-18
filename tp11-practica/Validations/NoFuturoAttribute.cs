using System.ComponentModel.DataAnnotations;

namespace SistemaVentas.Web.Validations // Ajusta el namespace al nombre de tu proyecto
{
    public class NoFuturoAttribute : ValidationAttribute
    {
        public NoFuturoAttribute()
        {
            // Mensaje de error por defecto si no escribes uno en el ViewModel
            ErrorMessage = "La fecha no puede ser posterior al día de hoy.";
        }

        public override bool IsValid(object? value)
        {
            // 1. Si es nulo, dejamos que el atributo [Required] se encargue del error.
            // Si devolvemos false aquí, tendrías dos errores por el mismo campo vacío.
            if (value == null)
            {
                return true;
            }

            // 2. Verificamos si el valor recibido es de tipo DateOnly
            if (value is DateOnly fechaIngresada)
            {
                // Obtenemos la fecha de hoy
                DateOnly hoy = DateOnly.FromDateTime(DateTime.Now);

                // Comparamos: Si la fecha ingresada es menor o igual a hoy, es válido (true)
                return fechaIngresada <= hoy;
            }

            // 3. (Opcional) Soporte para DateTime por si lo usas en otro lado
            if (value is DateTime fechaDt)
            {
                return fechaDt <= DateTime.Now;
            }

            // Si no es fecha, retornamos false (o true, según cuán estricto quieras ser)
            return false;
        }
    }
}