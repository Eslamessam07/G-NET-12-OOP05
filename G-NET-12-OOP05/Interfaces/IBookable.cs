

namespace G_NET_12_OOP05.Interfaces
{
    public interface IBookable
    {
        void Book();
        void Cancel();
        bool IsBooked { get; }
    }
}
