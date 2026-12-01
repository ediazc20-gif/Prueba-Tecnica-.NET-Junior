namespace GestionVentasApp.DTO
{
    // Envoltorio uniforme de todas las respuestas del API, para que el frontend
    // siempre sepa si la operación tuvo éxito y qué mensaje mostrar.
    public class ApiResponse<T>
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public T? Data { get; set; }

        public static ApiResponse<T> Ok(T data, string mensaje = "Operación exitosa.") =>
            new() { Exito = true, Mensaje = mensaje, Data = data };

        public static ApiResponse<T> Error(string mensaje) =>
            new() { Exito = false, Mensaje = mensaje, Data = default };
    }
}
