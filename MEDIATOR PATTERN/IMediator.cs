namespace HW_Modul07
{
    public interface IMediator
    {
        void RegisterUser(User user);
        void UnregisterUser(User user);
        void SendPublicMessage(string message, User sender);
        void SendPrivateMessage(string message, User sender, string receiverName);
    }
}