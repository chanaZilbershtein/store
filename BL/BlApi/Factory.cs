
namespace BlApi;

public static class Factory
{
    public static IBl Get()
    {
        //החזרת ממשק מסוג bl
        
        return new BlImplementation.Bl();
    }
}
