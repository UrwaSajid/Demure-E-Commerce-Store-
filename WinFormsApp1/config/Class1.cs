using Newtonsoft.Json.Serialization;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.config
{
    //public class PrivateDataMembersResolver : DefaultContractResolver
    //{
    //    protected override JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
    //    {
    //        JsonProperty property = base.CreateProperty(member, memberSerialization);
    //        if (property != null)
    //        {
    //            PropertyInfo propInfo = member as PropertyInfo;
    //            if (propInfo != null && propInfo.GetGetMethod(true).IsPrivate)
    //            {
    //                property.Readable = true;
    //                property.Writable = true;
    //            }
    //            else
    //            {
    //                FieldInfo fieldInfo = member as FieldInfo;
    //                if (fieldInfo != null && fieldInfo.IsPrivate)
    //                {
    //                    property.Readable = true;
    //                    property.Writable = true;
    //                }
    //            }
    //        }
    //        return property;
    //    }
    //}
    public class MyContractResolver : Newtonsoft.Json.Serialization.DefaultContractResolver
    {
        protected override IList<JsonProperty> CreateProperties(Type type, MemberSerialization memberSerialization)
        {
            var props = type.GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                            .Select(p => base.CreateProperty(p, memberSerialization))
                        .Union(type.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                                   .Select(f => base.CreateProperty(f, memberSerialization)))
                        .ToList();
            props.ForEach(p => { p.Writable = true; p.Readable = true; });
            return props;
        }
    }
}
