namespace PicPaySimplificado.Service.Interface
{
    public interface IAuthorizeService
    {
        Task<bool> AuthorizeAsync();
    }
}
