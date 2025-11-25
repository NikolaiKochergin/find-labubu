using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Source.Scripts.Common.ObservableBinding
{
  [AttributeUsage(AttributeTargets.Field)]
  public class BindAttribute : Attribute
  {
    public string Name { get; }

    public BindAttribute(string name)
    {
      Name = name;
    }
  }

  public static class BindResolver
  {
    // Ключ: (тип корня, имя бинда), значение: путь к полю
    private static readonly Dictionary<(Type, string), BoundPath> Cache = new();

    /// <summary>
    /// Получить ObservableValue<T> по имени бинда
    /// </summary>
    public static ObservableValue<T> GetObservable<T>(this object root, string bindName)
    {
      if (root == null) throw new ArgumentNullException(nameof(root));
      (Type, string bindName) key = (root.GetType(), bindName);

      if (!Cache.TryGetValue(key, out BoundPath path))
      {
        path = FindBoundPath(root.GetType(), bindName);

        Cache[key] = path ?? throw new Exception($"Bind \"{bindName}\" not found in type {root.GetType().Name}");
      }

      object value = path.GetValue(root);
      if (value is ObservableValue<T> observable)
        return observable;

      throw new InvalidCastException($"Field bound as \"{bindName}\" is not ObservableValue<{typeof(T).Name}>");
    }

    public static bool TryGetObservable<T>(this object root, string bindName, out ObservableValue<T> observable)
    {
      observable = null;
      try
      {
        observable = root.GetObservable<T>(bindName);
        return true;
      }
      catch
      {
        return false;
      }
    }

    public static void ClearCache() => Cache.Clear();

    // Путь к полю в виде цепочки FieldInfo
    private class BoundPath
    {
      private readonly FieldInfo[] _path;

      public BoundPath(IEnumerable<FieldInfo> fields)
      {
        _path = fields.ToArray();
      }

      public object GetValue(object root)
      {
        object current = root;
        foreach (FieldInfo field in _path)
        {
          if (current == null) return null;
          current = field.GetValue(current);
        }

        return current;
      }
    }

    // Рекурсивный поиск пути к полю с нужным [Bind("name")]
    private static BoundPath FindBoundPath(Type type, string bindName)
    {
      List<FieldInfo> path = new();
      return FindRecursive(type, bindName, path);

      BoundPath FindRecursive(Type currentType, string name, List<FieldInfo> currentPath)
      {
        foreach (FieldInfo field in currentType.GetFields(
                   BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public))
        {
          BindAttribute attr = field.GetCustomAttribute<BindAttribute>();
          if (attr?.Name == name)
          {
            List<FieldInfo> finalPath = new(currentPath) {field};
            return new BoundPath(finalPath);
          }

          if (field.FieldType.IsPrimitive || field.FieldType == typeof(string))
            continue;

          currentPath.Add(field);
          BoundPath nested = FindRecursive(field.FieldType, name, currentPath);
          if (nested != null)
            return nested;
          currentPath.RemoveAt(currentPath.Count - 1);
        }

        return null;
      }
    }
  }
}