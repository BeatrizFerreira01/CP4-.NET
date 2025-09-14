using System;

namespace GeoMasterApi.Models
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public class ShapeAttribute : Attribute
    {
        public string Name { get; }
        public ShapeAttribute(string name) => Name = name;
    }
}
