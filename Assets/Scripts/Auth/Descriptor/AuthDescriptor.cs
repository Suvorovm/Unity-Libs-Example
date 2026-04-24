using System;
using System.Xml.Serialization;

namespace Auth.Descriptor
{
    [XmlRoot("auth")]
    [Serializable]
    public class AuthDescriptor
    {
        [XmlElement("provider")]
        public ProviderDescriptor[] ProviderDescriptors = null!;
    }
}