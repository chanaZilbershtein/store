
namespace DO;

[Serializable]
public class DalNotExist : Exception
{
    public DalNotExist(string error) => throw new Exception(error);
}

[Serializable]
public class DalIsExist : Exception
{
    public DalIsExist(string error) => throw new Exception(error);
}