namespace Application.DTOs.Response
{
    public class GeneralResponseDto<T>
    {
        public bool Success { get; set; }
        public string Description { get; set; }
        public T Data { get; set; }
        public static GeneralResponseDto<T> Ok(T data, string description = "Operación exitosa") =>
        new GeneralResponseDto<T> { Success = true, Description = description, Data = data };

        public static GeneralResponseDto<T> Fail(string description) =>
            new GeneralResponseDto<T> { Success = false, Description = description, Data = default };
    }
}
