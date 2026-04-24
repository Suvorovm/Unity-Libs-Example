using System.Xml.Serialization;

namespace Auth.Model.Results
{
    public enum ProviderType
    {
        [XmlEnum("device")]
        Device = 0,
        
        [XmlEnum("google")]
        Google = 1,
        
        [XmlEnum("apple")]
        Apple = 2,
        
        [XmlEnum("facebook")]
        Facebook = 3,
        
        [XmlEnum("emailPassword")]
        EmailPassword = 4
    }
}