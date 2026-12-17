// Do not modify this file

using System.Reflection;

static class TestUtils
{
    public static FieldInfo? GetField(Type clsType, string fieldName)
    {
        FieldInfo? field = clsType.GetField(fieldName,
            BindingFlags.Public | BindingFlags.NonPublic |
            BindingFlags.Instance | BindingFlags.Static);

        return field ?? throw new InvalidOperationException($"(Class {clsType.Name}) field '{fieldName}' not found. (Are you sure it is a field and not a property?)");
    }

    // For a static field, parameter instance should be null
    public static T? GetFieldValue<T>(object? instance, Type clsType, string fieldName)
    {
        var field = clsType.GetField(
            fieldName,
            BindingFlags.Public | BindingFlags.NonPublic |
            BindingFlags.Instance | BindingFlags.Static);

        if (field == null)
        {
            PrintFieldNotFoundInClass(clsType, fieldName);
            return default;
        }

        if (!field.IsStatic && instance == null)
            throw new ArgumentNullException(
                nameof(instance),
                "Instance is required for non-static fields.");

        object? value = field.GetValue(field.IsStatic ? null : instance);

        return value is T t ? t : default;
    }

    public static void SetFieldValue<T>(object? instance, Type clsType, string fieldName, T value)
    {
        FieldInfo? field = clsType.GetField(fieldName,
            BindingFlags.Public | BindingFlags.NonPublic |
            BindingFlags.Instance | BindingFlags.Static);

        if (field == null)
        {
            PrintFieldNotFoundInClass(clsType, fieldName);
            return;
        }

        if (!field.IsStatic && instance == null)
            throw new ArgumentNullException(
                nameof(instance),
                "Instance is required for non-static fields.");

        field!.SetValue(null, value);
    }

    public static void PrintFieldType(Type clsType, string fieldName)
    {
        var field = clsType.GetField(fieldName,
            BindingFlags.Public | BindingFlags.NonPublic |
            BindingFlags.Instance | BindingFlags.Static);

        if (field == null)
        {
            PrintFieldNotFoundInClass(clsType, fieldName);
            return;
        }

        Type fieldType = field.FieldType;
        Console.WriteLine($"(Class {clsType.Name}) field '{fieldName}' type: {GetFriendlyTypeName(fieldType)}");
    }

    public static void PrintFieldType<TClass>(string fieldName)
    {
        PrintFieldType(typeof(TClass), fieldName);
    }

    public static void PrintFieldCount(Type clsType)
    {
        var fields = clsType.GetFields(
            BindingFlags.Public | BindingFlags.NonPublic |
            BindingFlags.Instance | BindingFlags.Static |
            BindingFlags.FlattenHierarchy);

        Console.WriteLine($"Class '{clsType.Name}' has {fields.Length} fields");
    }

    public static void PrintFieldCount<TClass>()
    {
        PrintFieldCount(typeof(TClass));
    }

    public static void PrintPropertyType(Type clsType, string propertyName)
    {
        var property = clsType.GetProperty(propertyName,
            BindingFlags.Public | BindingFlags.NonPublic |
            BindingFlags.Instance | BindingFlags.Static);

        if (property == null)
        {
            PrintPropertyNotFoundInClass(clsType, propertyName);
            return;
        }

        Type propertyType = property.PropertyType;
        Console.WriteLine($"(Class {clsType.Name}) property '{propertyName}' type: {GetFriendlyTypeName(propertyType)}");
    }

    public static void PrintPropertyType<T>(string propertyName)
    {
        PrintPropertyType(typeof(T), propertyName);
    }

    public static void PrintPropertyCount(Type clsType)
    {
        var properties = clsType.GetProperties(
            BindingFlags.Public | BindingFlags.NonPublic |
            BindingFlags.Instance | BindingFlags.Static |
            BindingFlags.FlattenHierarchy);

        Console.WriteLine($"Class '{clsType.Name}' has {properties.Length} properties");
    }

    public static void PrintPropertyCount<TClass>()
    {
        PrintPropertyCount(typeof(TClass));
    }

    // Read-only
    public static void PrintIsReadOnlyField(Type clsType, string fieldName)
    {
        var field = clsType.GetField(fieldName,
            BindingFlags.Public | BindingFlags.NonPublic |
            BindingFlags.Instance | BindingFlags.Static);

        if (field == null)
        {
            PrintFieldNotFoundInClass(clsType, fieldName);
            return;
        }

        Console.WriteLine($"(Class {clsType.Name}) field '{field.Name}' is read-only: {field.IsInitOnly}");
    }

    public static void PrintIsReadOnlyField<TClass>(string fieldName)
    {
        PrintIsReadOnlyField(typeof(TClass), fieldName);
    }

    // Constant
    public static void PrintIsConstantField(Type clsType, string fieldName)
    {
        var field = clsType.GetField(fieldName,
            BindingFlags.Public | BindingFlags.NonPublic |
            BindingFlags.Instance | BindingFlags.Static);

        if (field == null)
        {
            PrintFieldNotFoundInClass(clsType, fieldName);
            return;
        }

        Console.WriteLine($"(Class {clsType.Name}) field '{field.Name}' is constant: {field.IsLiteral}");
    }

    // Static
    public static void PrintIsStaticField(Type clsType, string fieldName)
    {
        var field = clsType.GetField(fieldName,
            BindingFlags.Public | BindingFlags.NonPublic |
            BindingFlags.Instance | BindingFlags.Static);

        if (field == null)
        {
            PrintFieldNotFoundInClass(clsType, fieldName);
            return;
        }

        Console.WriteLine($"(Class {clsType.Name}) field '{field.Name}' is static: {field.IsStatic}");
    }

    public static void PrintIsStaticProperty(Type clsType, string propertyName)
    {
        var property = clsType.GetProperty(propertyName,
            BindingFlags.Public | BindingFlags.NonPublic |
            BindingFlags.Instance | BindingFlags.Static);

        if (property == null)
        {
            PrintPropertyNotFoundInClass(clsType, propertyName);
            return;
        }

        bool isStatic = (property.GetMethod != null && property.GetMethod.IsStatic) ||
                        (property.SetMethod != null && property.SetMethod.IsStatic);
        Console.WriteLine($"(Class {clsType.Name}) property '{propertyName}' is static: {isStatic}");
    }

    public static void PrintIsStaticMethod(Type clsType, string methodName, Type[] parameterTypes)
    {
        var method = clsType.GetMethod(methodName,
            BindingFlags.Public | BindingFlags.NonPublic |
            BindingFlags.Instance | BindingFlags.Static,
            null, parameterTypes, null);

        if (method == null)
        {
            PrintMethodNotFoundInClass(clsType, methodName);
            return;
        }

        Console.WriteLine($"(Class {clsType.Name}) method '{methodName}' is static: {method.IsStatic}");
    }

    public static void PrintIsStaticClass(Type clsType)
    {
        Console.WriteLine($"Class {clsType.Name} is static: " +
            (clsType.IsAbstract && clsType.IsSealed));
    }

    public static void PrintMethodSignature(Type clsType, string methodName, Type[] parameterTypes)
    {
        var method = clsType.GetMethods(BindingFlags.Public | BindingFlags.NonPublic |
                                        BindingFlags.Instance | BindingFlags.Static)
            .FirstOrDefault(m =>
                m.Name == methodName &&
                m.GetParameters().Length == parameterTypes.Length &&
                m.GetParameters().Select(p =>
                {
                    var t = p.ParameterType;

                    if (t.IsGenericParameter)
                        return typeof(object); // placeholder meaning "any generic parameter"

                    return t.IsGenericType ? t.GetGenericTypeDefinition() : t;
                })
                .SequenceEqual(parameterTypes)
            );

        if (method == null)
        {
            PrintMethodNotFoundInClass(clsType, methodName);
            return;
        }

        string accessModifier =
            method.IsPublic ? "public" :
            method.IsFamily ? "protected" :
            method.IsAssembly ? "internal" :
            method.IsPrivate ? "private" :
            "unknown";

        string staticModifier = method.IsStatic ? "static" : "";

        string returnType = GetFriendlyReturnType(method);

        var parameters = method.GetParameters();
        string paramList = string.Join(", ",
            parameters.Select(p => $"{GetFriendlyTypeName(p.ParameterType, p)}")
        );

        Console.WriteLine($"{accessModifier} " +
                          (!string.IsNullOrEmpty(staticModifier) ? $"{staticModifier} " : "") +
                          $"{returnType} {method.Name}({paramList})");
    }

    // Polymorphism & Encapsulation
    public static void CheckConstructorsCorrect(Type clsType)
    {
        ConstructorInfo[] constructors = [.. clsType.GetConstructors(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
            .OrderBy(c => c.GetParameters().Length)
            .ThenBy(c => string.Join(",", c.GetParameters()
                .Select(p => p.ParameterType.Name)))
            .ThenBy(c => GetAccessModifierRank(c))];

        Console.WriteLine($"Class {clsType.Name} has {constructors.Length} constructor(s):");
        foreach (var constructor in constructors)
        {
            string accessModifier = constructor.IsPublic ? "public" :
                                    constructor.IsPrivate ? "private" :
                                    constructor.IsFamily ? "protected" : "internal";

            string parameters = string.Join(", ", constructor.GetParameters()
                .Select(p => $"{GetFriendlyTypeName(p.ParameterType)}"));

            Console.WriteLine($" - {accessModifier} {clsType.Name}({parameters})");
        }
    }

    // Encapsulation
    public static void PrintIsAccessModFieldCorrect(Type clsType, string fieldName, string modifier)
    {
        var field = clsType.GetField(fieldName,
            BindingFlags.Public | BindingFlags.NonPublic |
            BindingFlags.Instance | BindingFlags.Static);

        if (field == null)
        {
            PrintFieldNotFoundInClass(clsType, fieldName);
            return;
        }

        bool flag = modifier switch
        {
            "Public" => field.IsPublic,
            "Family" => field.IsFamily,
            "Private" => field.IsPrivate,
            _ => false,
        };
        Console.WriteLine($"(Class {GetFriendlyTypeName(clsType)}) field '{fieldName}' encapsulation: " +
            $"{(flag ? "Correct!" : "Incorrect.")}");
    }

    public static void PrintAreAccessModsPropertyCorrect(Type clsType, string propertyName, string getTest, string setTest)
    {
        var property = clsType.GetProperty(propertyName,
            BindingFlags.Public | BindingFlags.NonPublic |
            BindingFlags.Instance | BindingFlags.Static);

        if (property == null)
        {
            PrintPropertyNotFoundInClass(clsType, propertyName);
            return;
        }

        static void PrintAccessModsPropertyIncorrect(Type clsType, string propertyName)
        {
            Console.WriteLine($"(Class {clsType.Name}) property '{propertyName}' encapsulation: Incorrect");
        }

        if (getTest == null && property.CanRead ||
            getTest != null && !property.CanRead ||
            setTest == null && property.CanWrite ||
            setTest != null && !property.CanWrite)
        {
            PrintAccessModsPropertyIncorrect(clsType, propertyName);
            return;
        }

        if (property.CanRead)
        {
            bool getCorrect = getTest switch
            {
                "Public" => property.GetMethod!.IsPublic,
                "Family" => property.GetMethod!.IsFamily,
                "Private" => property.GetMethod!.IsPrivate,
                _ => false
            };
            if (getCorrect == false)
            {
                PrintAccessModsPropertyIncorrect(clsType, propertyName);
                return;
            }
        }

        if (property.CanWrite)
        {
            bool setCorrect = setTest switch
            {
                "Public" => property.SetMethod!.IsPublic,
                "Family" => property.SetMethod!.IsFamily,
                "Private" => property.SetMethod!.IsPrivate,
                _ => false
            };
            if (setCorrect == false)
            {
                PrintAccessModsPropertyIncorrect(clsType, propertyName);
                return;
            }
        }

        Console.WriteLine($"(Class {GetFriendlyTypeName(clsType)}) property '{propertyName}' encapsulation: Correct!");
    }

    public static void PrintAccessModMethodCorrect(Type clsType, string methodName, Type[] parameterTypes, string modifier)
    {
        var method = clsType.GetMethod(methodName,
            BindingFlags.Public | BindingFlags.NonPublic |
            BindingFlags.Instance | BindingFlags.Static,
            null, parameterTypes, null);

        if (method == null)
        {
            PrintMethodNotFoundInClass(clsType, methodName);
            return;
        }

        bool correctModifier = modifier switch
        {
            "Public" => method.IsPublic,
            "Family" => method.IsFamily,
            "Private" => method.IsPrivate,
            _ => false,
        };
        Console.WriteLine($"(Class {clsType.Name}) method '{methodName}' encapsulation is correct: {correctModifier}");
    }

    // For a static property, parameter instance should be null
    public static T? GetPropertyValue<T>(object? instance, Type clsType, string propertyName)
    {
        var property = clsType.GetProperty(
            propertyName,
            BindingFlags.Public | BindingFlags.NonPublic |
            BindingFlags.Instance | BindingFlags.Static);

        if (property == null)
        {
            PrintPropertyNotFoundInClass(clsType, propertyName);
            return default;
        }

        var getter = property.GetGetMethod(true) ?? throw new InvalidOperationException(
                $"Property '{propertyName}' does not have a getter.");
        if (!getter.IsStatic && instance == null)
            throw new ArgumentNullException(
                nameof(instance),
                "Instance is required for non-static properties.");

        object? value = property.GetValue(getter.IsStatic ? null : instance);

        return value is T t ? t : default;
    }

    public static T CreateWithNonPublicConstructor<T>(
        Type clsType,
        params object[] args)
    {
        var constructor = clsType.GetConstructor(
            BindingFlags.NonPublic | BindingFlags.Instance,
            binder: null,
            types: [.. args.Select(a => a.GetType())],
            modifiers: null);

        return constructor == null
            ? throw new MissingMethodException(
                $"Non-public constructor not found on {clsType.Name}")
            : (T)constructor.Invoke(args);
    }


    private static string GetFriendlyReturnType(MethodInfo method)
    {
        var type = method.ReturnType;

        if (type.FullName?.StartsWith("System.ValueTuple") == true)
        {
            string[]? tupleNames = null;

            var attr = method.ReturnParameter.GetCustomAttributesData()
                             .FirstOrDefault(a => a.AttributeType.FullName == "System.Runtime.CompilerServices.TupleElementNamesAttribute");
            if (attr?.ConstructorArguments.Count > 0)
            {
                tupleNames = (attr.ConstructorArguments[0].Value as IList<CustomAttributeTypedArgument>)
                    ?.Select(a => a.Value?.ToString())
                    .ToArray()!;
            }

            var genericArgs = type.GetGenericArguments();
            var elements = genericArgs.Select((t, i) =>
            {
                var name = tupleNames != null && i < tupleNames.Length ? tupleNames[i] : null;
                return name != null ? $"{GetFriendlyTypeName(t)} {name}" : $"{GetFriendlyTypeName(t)}";
            });

            return $"({string.Join(", ", elements)})";
        }

        return GetFriendlyTypeName(type);
    }

    private static string GetFriendlyTypeName(Type type)
    {
        return GetFriendlyTypeName(type, null); // Just pass `null` for ParameterInfo
    }
    private static string GetFriendlyTypeName(Type type, ParameterInfo? parameter = null)
    {
        if (type.FullName?.StartsWith("System.ValueTuple") == true)
        {
            var genericArgs = type.GetGenericArguments();
            string[]? tupleNames = null;

            if (parameter != null)
            {
                var attr = parameter.GetCustomAttributesData()
                                    .FirstOrDefault(a => a.AttributeType.FullName == "System.Runtime.CompilerServices.TupleElementNamesAttribute");
                if (attr?.ConstructorArguments.Count > 0)
                {
                    tupleNames = (attr.ConstructorArguments[0].Value as IList<CustomAttributeTypedArgument>)
                        ?.Select(a => a.Value?.ToString())
                        .ToArray()!;
                }
            }

            var elements = genericArgs.Select((t, i) =>
            {
                var name = tupleNames != null && i < tupleNames.Length ? tupleNames[i] : null;
                return name != null ? $"{GetFriendlyTypeName(t)} {name}" : $"{GetFriendlyTypeName(t)}";
            });

            return $"({string.Join(", ", elements)})";
        }
        else if (Nullable.GetUnderlyingType(type) is Type innerNullable)
        {
            return $"{GetFriendlyTypeName(innerNullable)}?";
        }
        else if (type.IsArray)
        {
            var elementType = type.GetElementType()!;
            int rank = type.GetArrayRank();
            if (rank == 1)
            {
                return $"{GetFriendlyTypeName(elementType)}[]";
            }
            else
            {
                return $"{GetFriendlyTypeName(elementType)}[{new string(',', rank - 1)}]";
            }
        }
        else if (type.IsGenericType)
        {
            var genericTypeName = type.Name.Split('`')[0];
            var genericArgs = type.GetGenericArguments().Select(t => GetFriendlyTypeName(t));
            return $"{genericTypeName}<{string.Join(", ", genericArgs)}>";
        }

        return TypeAliases.TryGetValue(type, out var alias) ? alias : type.Name;
    }


    private static readonly Dictionary<Type, string> TypeAliases = new()
    {
        { typeof(void), "void" },
        { typeof(int), "int" },
        { typeof(string), "string" },
        { typeof(bool), "bool" },
        { typeof(object), "object" },
        { typeof(double), "double" },
        { typeof(float), "float" },
        { typeof(decimal), "decimal" },
        { typeof(byte), "byte" },
        { typeof(char), "char" },
        { typeof(long), "long" },
        { typeof(short), "short" },
        { typeof(uint), "uint" },
        { typeof(ulong), "ulong" },
        { typeof(ushort), "ushort" },
        { typeof(sbyte), "sbyte" }
    };

    private static int GetAccessModifierRank(MethodBase method)
    {
        return method.IsPublic ? 1 :
               method.IsFamily ? 2 :
               method.IsAssembly ? 3 :
               method.IsPrivate ? 4 :
               5;
    }

    // Inheritance
    public static void PrintDoesClassInheritFrom(Type baseType, Type derivedType)
    {
        Console.WriteLine($"{derivedType} inherits from {baseType}: "
            + derivedType.IsSubclassOf(baseType));
    }

    public static void PrintIsVirtualMethod(Type clsType, string methodName, Type[] parameterTypes)
    {
        var method = clsType.GetMethod(methodName,
            BindingFlags.Public | BindingFlags.NonPublic |
            BindingFlags.Instance | BindingFlags.Static,
            null, parameterTypes, null);

        if (method == null)
        {
            PrintMethodNotFoundInClass(clsType, methodName);
            return;
        }

        Console.WriteLine($"(Class {clsType.Name}) method '{methodName}' is virtual: {method.IsVirtual}");
    }

    public static void PrintIsOverriddenMethod(Type baseType, Type derivedType, string methodName, Type[] parameterTypes)
    {
        BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        var baseMethod = baseType.GetMethod(methodName, flags,
            null, parameterTypes, null);
        var derivedMethod = derivedType.GetMethod(methodName, flags,
            null, parameterTypes, null);

        if (baseMethod == null)
        {
            PrintMethodNotFoundInClass(baseType, methodName);
            return;
        }
        if (derivedMethod == null)
        {
            PrintMethodNotFoundInClass(derivedType, methodName);
            return;
        }

        Console.WriteLine($"(Class {baseType.Name}) method '{methodName}' is overridden in {derivedType.Name}: " +
            (!ReferenceEquals(baseMethod, derivedMethod)));
    }

    public static void PrintIsVirtualProperty(Type clsType, string propertyName)
    {
        var property = clsType.GetProperty(propertyName,
            BindingFlags.Public | BindingFlags.NonPublic |
            BindingFlags.Instance | BindingFlags.Static);

        if (property == null)
        {
            PrintPropertyNotFoundInClass(clsType, propertyName);
            return;
        }

        var method = GetFirstAvailableAccessor(property);
        if (method == null)
        {
            Console.WriteLine($"(Class {clsType}) property '{propertyName}' has no accessible getter or setter.");
            return;
        }

        Console.WriteLine($"(Class {clsType}) property '{propertyName}' is virtual: " +
            $"{method.IsVirtual}");
    }

    public static void PrintIsOverriddenProperty(Type baseType, Type derivedType, string propertyName)
    {
        var baseProperty = baseType.GetProperty(propertyName,
            BindingFlags.Public | BindingFlags.NonPublic |
            BindingFlags.Instance | BindingFlags.Static);
        var derivedProperty = derivedType.GetProperty(propertyName,
            BindingFlags.Public | BindingFlags.NonPublic |
            BindingFlags.Instance | BindingFlags.Static);

        bool isBasePropertyNull = baseProperty == null;
        bool isDerivedPropertyNull = derivedProperty == null;
        if (isBasePropertyNull)
            PrintPropertyNotFoundInClass(baseType, propertyName);
        if (isDerivedPropertyNull)
            PrintPropertyNotFoundInClass(derivedType, propertyName);
        if (isBasePropertyNull || isDerivedPropertyNull) { return; }

        Console.WriteLine($"(Class {derivedType}) property '{propertyName}' is overridden: " +
            (!ReferenceEquals(baseProperty, derivedProperty)));
    }

    // Abstraction: interfaces
    public static void PrintIsInterface(Type type)
    {
        Console.WriteLine($"{type.Name} is an Interface: {type.IsInterface}");
    }

    public static void PrintIsInterfaceImplementedBy(Type interfaceType, Type clsType)
    {
        string className = GetFriendlyTypeName(clsType);
        string interfaceName = GetFriendlyTypeName(interfaceType);
        Console.WriteLine($"{interfaceName} is implemented by {className}: "
            + interfaceType.IsAssignableFrom(clsType));
    }
    public static void PrintIsInterfaceNotImplementedBy(Type interfaceType, Type clsType)
    {
        string className = GetFriendlyTypeName(clsType);
        string interfaceName = GetFriendlyTypeName(interfaceType);
        Console.WriteLine($"{interfaceName} is NOT implemented by {className}: "
            + !interfaceType.IsAssignableFrom(clsType));
    }

    public static void PrintInterfaceMembers(Type interfaceType)
    {
        Console.WriteLine($"Interface {GetFriendlyTypeName(interfaceType)} members:");

        Console.WriteLine(" - Methods:");
        var methods = interfaceType
            .GetMethods()
            .OrderBy(m => m.Name)
            .ThenBy(m => string.Join(",", m.GetParameters().Select(p => p.ParameterType.FullName)))
            .ToList();

        foreach (var method in methods)
        {
            var parameters = string.Join(", ", method.GetParameters().Select(p => p.ParameterType.Name));
            Console.WriteLine($"   - {method.Name}({parameters})");
        }

        Console.WriteLine(" - Properties:");
        var properties = interfaceType
            .GetProperties()
            .OrderBy(p => p.Name)
            .ToList();

        foreach (var prop in properties)
        {
            Console.WriteLine($"   - {prop.Name} : {GetFriendlyTypeName(prop.PropertyType)}");
        }
    }

    // Abstraction: abstract classes
    public static void PrintIsAbstractClass(Type clsType)
    {
        Console.WriteLine($"Class '{clsType.Name}' is Abstract: "
            + (clsType.IsAbstract && !clsType.IsInterface));
    }

    public static void PrintIsAbstractMethod(Type clsType, string methodName, Type[] parameterTypes)
    {
        var method = clsType.GetMethod(methodName,
            BindingFlags.Public | BindingFlags.NonPublic |
            BindingFlags.Instance | BindingFlags.Static,
            null, parameterTypes, null);

        if (method == null)
        {
            PrintMethodNotFoundInClass(clsType, methodName);
            return;
        }

        Console.WriteLine($"(Class {clsType.Name}) method '{methodName}' has no implementation: {method.IsAbstract}");
    }

    // Generics

    public static void PrintGenericClassConstraints(Type clsType)
    {
        if (!clsType.IsGenericTypeDefinition)
        {
            Console.WriteLine($"Class '{clsType.Name}' is not a generic type definition.");
            return;
        }

        Console.WriteLine($"Inspecting generic constraints for Class '{GetFriendlyTypeName(clsType)}':");

        var genericArgs = clsType.GetGenericArguments();
        foreach (var arg in genericArgs)
        {
            Console.WriteLine($" - Generic parameter: {arg.Name}");

            var constraints = arg.GetGenericParameterConstraints().ToList();

            var classConstraint = constraints.FirstOrDefault(c => c.IsClass);
            var interfaceConstraints = constraints.Where(c => c.IsInterface).OrderBy(c => c.Name).ToList();

            if (classConstraint == null && interfaceConstraints.Count == 0)
            {
                Console.WriteLine("  (No constraints)");
            }
            else
            {
                if (classConstraint != null)
                {
                    Console.WriteLine($"  Must be (or be derived from) a: {GetFriendlyTypeName(classConstraint)}");
                }

                if (interfaceConstraints.Count > 0)
                {
                    Console.WriteLine("  Must implement:");
                    foreach (var c in interfaceConstraints)
                    {
                        Console.WriteLine($"    - {GetFriendlyTypeName(c)}");
                    }
                }
            }
        }
    }

    public static void PrintIsFieldGeneric(Type clsType, string fieldName)
    {
        var field = clsType.GetField(fieldName,
            BindingFlags.Public | BindingFlags.NonPublic |
            BindingFlags.Instance | BindingFlags.Static);

        if (field == null)
        {
            PrintFieldNotFoundInClass(clsType, fieldName);
            return;
        }

        Type fieldType = field.FieldType;
        Console.WriteLine($"(Class {GetFriendlyTypeName(clsType)}) field '{fieldName}' is generic: {fieldType.IsGenericType}");
    }

    public static void PrintIsFieldListOfGenericType(Type clsType, string fieldName, Type expectedGenericArgument)
    {
        var field = clsType.GetField(fieldName,
            BindingFlags.Public | BindingFlags.NonPublic |
            BindingFlags.Instance | BindingFlags.Static);

        if (field == null)
        {
            PrintFieldNotFoundInClass(clsType, fieldName);
            return;
        }

        Type fieldType = field.FieldType;
        if (!fieldType.IsGenericType)
        {
            Console.WriteLine($"(Class {GetFriendlyTypeName(clsType)}) field '{fieldName}' is not generic");
            return;
        }

        Type genericTypeDefinition = fieldType.GetGenericTypeDefinition();
        Type[] genericArguments = fieldType.GetGenericArguments();

        bool isList = genericTypeDefinition == typeof(List<>);  // Ensure it's a List<T>
        bool correctGenericArgument =
            genericArguments.Length > 0 &&
            (
                genericArguments[0] == expectedGenericArgument ||                   // exact type match
                genericArguments[0].IsGenericParameter                          // T, U, etc.
            );
        Console.WriteLine($"(Class {GetFriendlyTypeName(clsType)}) field '{fieldName}' is a List<{expectedGenericArgument.Name}>: {isList && correctGenericArgument}");
    }

    public static void PrintIsFieldTypeArray(Type clsType, string fieldName)
    {
        var field = clsType.GetField(fieldName,
            BindingFlags.Public | BindingFlags.NonPublic |
            BindingFlags.Instance | BindingFlags.Static);

        if (field == null)
        {
            Console.WriteLine($"(Class {clsType.Name}) field '{fieldName}' not found. (Are you sure it is a field and not a property?)");
            return;
        }

        Type fieldType = field.FieldType;
        if (fieldType.IsArray)
        {
            Type? elementType = fieldType.GetElementType();

            if (elementType?.IsArray == true)
            {
                Console.WriteLine($"{fieldName} is a jagged array.");
            }
            else if (fieldType.GetArrayRank() > 1)
            {
                Console.WriteLine($"{fieldName} is a multidimensional array.");
            }
            else
            {
                Console.WriteLine($"{fieldName} is a one-dimensional array.");
            }
        }
        else
        {
            Console.WriteLine($"{fieldName} is not an array.");
        }
    }

    // Helper methods
    private static void PrintFieldNotFoundInClass(Type clsType, string fieldName)
    {
        Console.WriteLine($"(Class {clsType.Name}) field '{fieldName}' not found. (Are you sure it is a field and not a property?)");
    }

    private static void PrintPropertyNotFoundInClass(Type clsType, string propertyName)
    {
        Console.WriteLine($"(Class {clsType.Name}) property '{propertyName}' not found. (Are you sure it is a property and not a field?)");
    }

    private static void PrintMethodNotFoundInClass(Type clsType, string methodName)
    {
        Console.WriteLine($"(Class {clsType.Name}) method {methodName} not found");
    }

    private static MethodInfo? GetFirstAvailableAccessor(PropertyInfo property)
    {
        return property.GetGetMethod() ?? property.GetSetMethod();
    }

    // enum
    public static void PrintAllEnumMembers<T>() where T : Enum
    {
        List<T> values = [.. Enum.GetValues(typeof(T)).Cast<T>()];

        Console.WriteLine($"Printing all members of (enum)eration {typeof(T).Name}:");
        foreach (T value in values
            .OrderBy(v => v.ToString()).ToList())
        {
            Console.WriteLine(" - {0}", value);
        }
    }

    public static void PrintAllEnumValues<T>() where T : Enum
    {
        List<T> values = [.. Enum.GetValues(typeof(T)).Cast<T>()];

        Console.WriteLine($"Printing all members and their values of (enum)eration {typeof(T).Name}:");
        foreach (T value in values)
        {
            Console.WriteLine(" - {0} ({0:D})", value);
        }
    }

    // Recursion

    public static void PrintIsRecursive(Type clsType, string methodName, Type[] parameterTypes)
    {
        var method = clsType.GetMethod(methodName,
            BindingFlags.Public | BindingFlags.NonPublic |
            BindingFlags.Instance | BindingFlags.Static,
            null, parameterTypes, null);

        if (method == null)
        {
            Console.WriteLine($"Class {clsType.Name}: method {methodName}({string.Join(", ", parameterTypes.Select(GetFriendlyTypeName))}) not found");
            return;
        }

        string returnType = GetFriendlyReturnType(method);
        string methodSignature = GetMethodSignature(method);
        Console.WriteLine($"'{returnType} {methodSignature}' is recursive and the recursive call(s) occur within this method: {IsRecursive(method)}");
    }

    private static bool IsRecursive(MethodInfo method)
    {
        MethodBody body = method.GetMethodBody() ?? throw new ArgumentException($"Unexpected args value: {method.Name}", method.Name);

        var ilBytes = body.GetILAsByteArray();
        if (ilBytes == null) { return false; }

        for (int i = 0; i < ilBytes.Length - 4; i++)
        {
            // direct call
            if (ilBytes[i] == 0x28) // call
            {
                int token = BitConverter.ToInt32(ilBytes, i + 1);
                if (token == method.MetadataToken)
                    return true;
            }

            // delegate creation
            if (ilBytes[i] == 0x06) // ldftn
            {
                int token = BitConverter.ToInt32(ilBytes, i + 1);
                if (token == method.MetadataToken)
                    return true;
            }
        }

        return false;
    }

    private static string GetMethodSignature(MethodInfo method)
    {
        var friendlyParams = string.Join(", ", method!
            .GetParameters()
            .Select(p => GetFriendlyTypeName(p.ParameterType)));
        return $"{method.Name}({friendlyParams})";
    }
}