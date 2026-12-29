using System.Linq;

namespace Macad.Occt.Generator;

public class EqualityMethodPass : Pass
{
    //--------------------------------------------------------------------------------------------------

    protected override bool ProcessClass(ClassDecl cd)
    {
        var isEqualMethod = cd.Methods.FirstOrDefault(md => md.Name == "IsEqual" && md.Parameters.Count == 1);
        bool hasEqualMethod = isEqualMethod?.Parameters.FirstOrDefault()?.Type.Name == cd.Name;
        var isSameMethod = cd.Methods.FirstOrDefault(md => md.Name == "IsSame" && md.Parameters.Count == 1);
        bool hasSameMethod = isSameMethod?.Parameters.FirstOrDefault()?.Type.Name == cd.Name;

        if (hasEqualMethod || hasSameMethod)
        {
            var equalsMethod = new MethodDecl
            {
                Name = "Equals",
                Class = cd,
                IsOverride = true,
                BodyGenerate = _EqualsBodyGenerate,
                Type = new TypeDecl
                {
                    Name = "bool",
                    Wrapper = FundamentalTypeWrapper.Instance
                },
                Parameters = new()
                {
                    new ParameterDecl
                    {
                        Name = "obj",
                        Type = new TypeDecl()
                        {
                            Name = "System::Object^",
                            Wrapper = CustomWrapper.Instance
                        }
                    }
                }
            };
            cd.Methods.Add(equalsMethod);
        }

        if (hasSameMethod)
        {
            cd.Interfaces.Add($"System::IEquatable<{cd.Name}^>");
            var equalsGenericMethod = new MethodDecl
            {
                Name = "Equals",
                Class = cd,
                IsVirtual = true,
                BodyGenerate = _EqualsGenericBodyGenerate,
                Type = new TypeDecl
                {
                    Name = "bool",
                    Wrapper = FundamentalTypeWrapper.Instance
                },
                Parameters = new()
                {
                    new ParameterDecl
                    {
                        Name = "other",
                        Type = new TypeDecl()
                        {
                            Name = cd.FullName,
                            Element = cd,
                            Wrapper = ClassWrapper.Instance
                        }
                    }
                }
            };
            cd.Methods.Add(equalsGenericMethod);
        }

        if (cd.HasHashStruct)
        {
            var getHashCodeMethod = new MethodDecl
            {
                Name = "GetHashCode",
                Class = cd,
                IsOverride = true,
                BodyGenerate = _HashCodeBodyGenerate,
                Type = new TypeDecl
                {
                    Name = "int",
                    Wrapper = FundamentalTypeWrapper.Instance
                },
            };
            cd.Methods.Add(getHashCodeMethod);
        }
        return base.ProcessClass(cd);
    }

    //--------------------------------------------------------------------------------------------------

    void _EqualsBodyGenerate(MethodDecl method, SourceWriter w)
    {
        var comparer = _GetComparerMethod(method);
        if (comparer == null)
            return;

        w.WriteLine("if(obj == nullptr)");
        w.WriteLine("{");
        w.WriteLine("return false;", 1);
        w.WriteLine("}");

        w.WriteLine("if(ReferenceEquals(this, obj))");
        w.WriteLine("{");
        w.WriteLine("return true;", 1);
        w.WriteLine("}");

        w.WriteLine($"System::Type^ myType = Macad::Occt::{method.Class.FullName}::GetType();");
        w.WriteLine($"System::Type^ objType = obj->GetType();");
        w.WriteLine($"if (myType->Equals(objType) || objType->IsSubclassOf(myType))");
        w.WriteLine("{");
        w.Indent();

        w.Write(comparer.IsStatic 
            ? $"bool _result = ::{method.Class.Name}::{comparer.NativeName}("
            : $"bool _result = NativeInstance->{comparer.NativeName}(");
        var pd = comparer.Parameters[0];
        w.Write(pd.Type.IsPointer || pd.Type.IsHandle ? $"(({method.Class.Name}^)obj)->NativeInstance" 
                                                      : $"*(({method.Class.Name}^)obj)->NativeInstance");
        w.WriteLine(");");
        w.WriteReturnAndKeepAlive("_result", "this", "obj");
        w.Outdent();
        w.WriteLine("}");
        w.WriteLine("return false;");
    }

    //--------------------------------------------------------------------------------------------------

    void _EqualsGenericBodyGenerate(MethodDecl method, SourceWriter w)
    {
        var comparer = _GetComparerMethod(method);
        if (comparer == null)
            return;

        w.WriteLine("if(other == nullptr)");
        w.WriteLine("{");
        w.WriteLine("return false;", 1);
        w.WriteLine("}");

        w.WriteLine("if(ReferenceEquals(this, other))");
        w.WriteLine("{");
        w.WriteLine("return true;", 1);
        w.WriteLine("}");

        w.Write(comparer.IsStatic
            ? $"bool _result = ::{method.Class.Name}::{comparer.NativeName}("
            : $"bool _result = NativeInstance->{comparer.NativeName}(");
        var pd = comparer.Parameters[0];
        w.Write(pd.Type.IsPointer || pd.Type.IsHandle ? $"(({method.Class.Name}^)other)->NativeInstance"
            : $"*(({method.Class.Name}^)other)->NativeInstance");
        w.WriteLine(");");
        w.WriteReturnAndKeepAlive("_result", "this", "other");
    }

    //--------------------------------------------------------------------------------------------------

    static MethodDecl _GetComparerMethod(MethodDecl method)
    {
        var candidate = method.Class.Methods.FirstOrDefault(md => md.Name == "IsSame");
        if (candidate?.Parameters.Count == 1)
        {
            return candidate;
        }
        candidate = method.Class.Methods.FirstOrDefault(md => md.Name == "IsEqual");
        if (candidate?.Parameters.Count == 1)
        {
            return candidate;
        }
        return null;
    }

    //--------------------------------------------------------------------------------------------------

    void _HashCodeBodyGenerate(MethodDecl method, SourceWriter w)
    {
        w.WriteLine($"int _result = (int)std::hash<::{method.Class.Name}>{{}}(*NativeInstance);");
        w.WriteReturnAndKeepAlive("_result", "this");
    }

    //--------------------------------------------------------------------------------------------------

}