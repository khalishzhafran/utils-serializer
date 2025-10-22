# Unity Serializer Utilities

This package provides a set of generic serialization utilities for Unity projects, including:

-   `InterfaceReference<TInterface, TObject>`: Serialize references to Unity objects by interface.
-   `ObjectPair<TKey, TValue>`: Serializable key-value pairs.
-   `ObjectPairDictionary<TKey, TValue>`: Dictionary-like collection for Unity serialization.
-   `ObjectPairList<TKey, TValue>`: List of key-value pairs.
-   `UniqueType<T>`: Ensures uniqueness of a type value.
-   `UniqueTypeCollection<T>` and `UniqueTypeList<T>`: Collections of unique types.

## Features

-   Serialize interface references in Unity Inspector
-   Serializable key-value pairs and collections
-   Dictionary and list utilities compatible with Unity serialization
-   Unique type enforcement for collections
-   Editor drawer for interface references

## Usage

### InterfaceReference<TInterface, TObject>

Serialize a reference to a Unity object by its interface:

```csharp
using Litsch.Utilities;

public class MyComponent : MonoBehaviour, IMyInterface { }

public class Example : MonoBehaviour {
	public InterfaceReference<IMyInterface, MyComponent> reference;
}
```

### ObjectPair<TKey, TValue>

Serializable key-value pair:

```csharp
using Litsch.Utilities;

var pair = new ObjectPair<string, int>("score", 100);
```

### ObjectPairDictionary<TKey, TValue>

Dictionary-like collection for Unity serialization:

```csharp
using Litsch.Utilities;

public ObjectPairDictionary<string, int> dictionary;
```

### UniqueType<T>

Ensures uniqueness of a type value:

```csharp
using Litsch.Utilities;

var unique = new UniqueType<string>("PlayerID");
```

## API Reference

### InterfaceReference<TInterface, TObject>

-   `Value`: Gets or sets the interface value
-   `UnderlyingValue`: Gets or sets the underlying Unity object

### ObjectPair<TKey, TValue>

-   `Key`: The key
-   `Value`: The value

### ObjectPairDictionary<TKey, TValue>

-   `Keys`: Collection of keys
-   `Values`: Collection of values
-   `TryGetValue(key, out value)`: Try to get value by key
-   Handles duplicate keys on deserialization

### UniqueType<T>

-   `Value`: The unique value

## Installation

### Option 1: Unity Git Package Manager (Recommended)

Add the following line to your project's `manifest.json` dependencies:

```json
"com.ran-utils.serializer": "https://github.com/khalishzhafran/utils-serializer.git"
```

### Option 2: Manual Copy

Copy the `Runtime/Serializer` folder into your Unity project's `Assets` directory.

## License

Copyright (c) 2025 Ran. Free to use, modify, and distribute for personal and commercial projects as long as this notice remains intact.
