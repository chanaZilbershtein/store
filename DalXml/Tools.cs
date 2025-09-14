

using System.Xml.Linq;
using System.Xml.Serialization;

namespace Dal;

internal static class Tools<T> 
{
    public static List<T> DeserializeList(XmlSerializer serializer,String fileName)
    {
        List<T> t;
        using (FileStream XmlReader = new FileStream(fileName, FileMode.Open, FileAccess.Read))
        {
            t = serializer.Deserialize(XmlReader) as List<T>;
        }
        return t;
    }

    public static void SerializeList(XmlSerializer serializer, String fileName, List<T> t)
    {
        using (StreamWriter sw = new StreamWriter(fileName))
        {

            serializer.Serialize(sw, t);
            
        }
    }
}
