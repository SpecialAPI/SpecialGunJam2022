using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;

namespace PrefabAPI
{
    /// <summary>
    /// The core class of PrefabAPI that can allow the user to build custom prefabs at runtime.
    /// </summary>
    public static class PrefabBuilder
    {
        /// <summary>
        /// Initializes PrefabAPI. You don't actually need to call this 
        /// </summary>
        public static void Init()
        {
            if (m_initialized)
            {
                return;
            }
            m_assetBundles = new List<AssetBundle>();
            m_initialized = true;
            m_builtObjects = new List<GameObject>();
        }

        /// <summary>
        /// Builds an empty prefab <see cref="GameObject"/> with the name of <paramref name="name"/>.
        /// </summary>
        /// <param name="name">The name that will be given to the prefab <see cref="GameObject"/>.</param>
        /// <returns>The created prefab <see cref="GameObject"/>.</returns>
        public static GameObject BuildObject(string name)
        {
            if(m_assetBundles == null || m_builtObjects == null)
            {
                Init();
            }
            byte[] bundleBytes = AssetBundleBuilder.BuildBundleFile("runtimebundle" + m_bundlesBuilt);
            m_bundlesBuilt++;
            AssetBundle bundle = AssetBundle.LoadFromMemory(bundleBytes);
            m_assetBundles.Add(bundle);
            GameObject prefab = bundle.LoadAsset<GameObject>("object");
            prefab.name = name;
            m_builtObjects.Add(prefab);
            return prefab;
        }

        /// <summary>
        /// Clones <paramref name="toClone"/> into a new prefab <see cref="GameObject"/>.
        /// </summary>
        /// <param name="toClone">The <see cref="GameObject"/> to clone.</param>
        /// <returns>The clone of <paramref name="toClone"/>.</returns>
        public static GameObject Clone(GameObject toClone)
        {
            GameObject clone = BuildObject(toClone.name + " Clone");
            Dictionary<Tuple<MemberInfo, object>, int> componentsInChildren = new Dictionary<Tuple<MemberInfo, object>, int>();
            Dictionary<Tuple<MemberInfo, object>, int> gameObjectsInChildren = new Dictionary<Tuple<MemberInfo, object>, int>();
            List<Tuple<MemberInfo, object>> gameObjects = new List<Tuple<MemberInfo, object>>();
            foreach (Component c in toClone.GetComponents<Component>())
            {
                if (clone.GetComponent(c.GetType()) == null)
                {
                    clone.AddComponent(c.GetType());
                }
                foreach (PropertyInfo inf in c.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                {
                    if (inf.CanWrite && inf.CanRead)
                    {
                        try
                        {
                            object val = inf.GetValue(c, new object[0]);
                            bool overrideSet = false;
                            if (val is Component)
                            {
                                if (toClone.GetComponentsInChildren<Component>().ToList().Contains(val as Component))
                                {
                                    componentsInChildren.Add(new Tuple<MemberInfo, object>(inf, clone.GetComponent(c.GetType())), toClone.GetComponentsInChildren<Component>().ToList().IndexOf((val as Component)));
                                    overrideSet = true;
                                }
                            }
                            else if (val is GameObject go)
                            {
                                if(toClone.transform.GetChildObjects().Contains(val as GameObject))
                                {
                                    gameObjectsInChildren.Add(new Tuple<MemberInfo, object>(inf, clone.GetComponent(c.GetType())), toClone.transform.GetChildObjects().IndexOf(val as GameObject));
                                    overrideSet = true;
                                }
                                else if (go == toClone.gameObject)
                                {
                                    gameObjects.Add(new Tuple<MemberInfo, object>(inf, clone.GetComponent(c.GetType())));
                                }
                            }
                            if (!overrideSet)
                            {
                                inf.SetValue(clone.GetComponent(c.GetType()), val, new object[0]);
                            }
                        }
                        catch { }
                    }
                }
                foreach (FieldInfo inf in c.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                {
                    object val = inf.GetValue(c);
                    bool overrideSet = false;
                    if (val is Component)
                    {
                        if (toClone.GetComponentsInChildren<Component>().ToList().Contains(val as Component))
                        {
                            componentsInChildren.Add(new Tuple<MemberInfo, object>(inf, clone.GetComponent(c.GetType())), toClone.GetComponentsInChildren<Component>().ToList().IndexOf((val as Component)));
                            overrideSet = true;
                        }
                    }
                    else if (val is GameObject go)
                    {
                        if (toClone.transform.GetChildObjects().Contains(val as GameObject))
                        {
                            gameObjectsInChildren.Add(new Tuple<MemberInfo, object>(inf, clone.GetComponent(c.GetType())), toClone.transform.GetChildObjects().IndexOf(val as GameObject));
                            overrideSet = true;
                        }
                        else if(go == toClone.gameObject)
                        {
                            gameObjects.Add(new Tuple<MemberInfo, object>(inf, clone.GetComponent(c.GetType())));
                        }
                    }
                    if (!overrideSet)
                    {
                        inf.SetValue(clone.GetComponent(c.GetType()), val);
                    }
                }
                foreach (Type inter in c.GetType().GetInterfaces())
                {
                    foreach (PropertyInfo inf in inter.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                    {
                        if (inf.CanWrite && inf.CanRead)
                        {
                            try
                            {
                                object val = inf.GetValue(c, new object[0]);
                                bool overrideSet = false;
                                if (val is Component)
                                {
                                    if (toClone.GetComponentsInChildren<Component>().ToList().Contains(val as Component))
                                    {
                                        componentsInChildren.Add(new Tuple<MemberInfo, object>(inf, clone.GetComponent(c.GetType())), toClone.GetComponentsInChildren<Component>().ToList().IndexOf((val as Component)));
                                        overrideSet = true;
                                    }
                                }
                                else if (val is GameObject go)
                                {
                                    if (toClone.transform.GetChildObjects().Contains(val as GameObject))
                                    {
                                        gameObjectsInChildren.Add(new Tuple<MemberInfo, object>(inf, clone.GetComponent(c.GetType())), toClone.transform.GetChildObjects().IndexOf(val as GameObject));
                                        overrideSet = true;
                                    }
                                    else if (go == toClone.gameObject)
                                    {
                                        gameObjects.Add(new Tuple<MemberInfo, object>(inf, clone.GetComponent(c.GetType())));
                                    }
                                }
                                if (!overrideSet)
                                {
                                    inf.SetValue(clone.GetComponent(c.GetType()), val, new object[0]);
                                }
                            }
                            catch { }
                        }
                    }
                }
            }
            foreach (Transform child in toClone.transform)
            {
                GameObject childClone = CloneChild(child.gameObject, toClone, out var cip, out var goip, out var gos);
                componentsInChildren.AddRange(cip);
                gameObjectsInChildren.AddRange(goip);
                gameObjects.AddRange(gos);
                childClone.transform.parent = clone.transform;
                childClone.transform.localPosition = child.localPosition;
                childClone.transform.localRotation = child.localRotation;
                childClone.transform.localScale = child.localScale;
            }
            foreach(KeyValuePair<Tuple<MemberInfo, object>, int> kvp in componentsInChildren)
            {
                MemberInfo mi = kvp.Key.First;
                Component c = clone.GetComponentsInChildren<Component>()[kvp.Value];
                if(mi is PropertyInfo)
                {
                    PropertyInfo pi = mi as PropertyInfo;
                    try
                    {
                        pi.SetValue(kvp.Key.Second, c, new object[0]);
                    }
                    catch { }
                }
                else if(mi is FieldInfo)
                {
                    FieldInfo fi = mi as FieldInfo;
                    fi.SetValue(kvp.Key.Second, c);
                }
            }
            foreach (KeyValuePair<Tuple<MemberInfo, object>, int> kvp in gameObjectsInChildren)
            {
                MemberInfo mi = kvp.Key.First;
                GameObject go = clone.transform.GetChildObjects()[kvp.Value];
                if (mi is PropertyInfo)
                {
                    PropertyInfo pi = mi as PropertyInfo;
                    try
                    {
                        pi.SetValue(kvp.Key.Second, go, new object[0]);
                    }
                    catch { }
                }
                else if (mi is FieldInfo)
                {
                    FieldInfo fi = mi as FieldInfo;
                    fi.SetValue(kvp.Key.Second, go);
                }
            }
            foreach(Tuple<MemberInfo, object> t in gameObjects)
            {
                MemberInfo mi = t.First;
                GameObject go = clone;
                if (mi is PropertyInfo)
                {
                    PropertyInfo pi = mi as PropertyInfo;
                    try
                    {
                        pi.SetValue(t.Second, go, new object[0]);
                    }
                    catch { }
                }
                else if (mi is FieldInfo)
                {
                    FieldInfo fi = mi as FieldInfo;
                    fi.SetValue(t.Second, go);
                }
            }
            return clone;
        }

        private static GameObject CloneChild(GameObject toClone, GameObject ultimateParent, out Dictionary<Tuple<MemberInfo, object>, int> componentsInChildren, out Dictionary<Tuple<MemberInfo, object>, int> gameObjectsInChildren, out List<Tuple<MemberInfo, 
            object>> gameObjects)
        {
            GameObject clone = BuildObject(toClone.name + " Clone");
            componentsInChildren = new Dictionary<Tuple<MemberInfo, object>, int>();
            gameObjectsInChildren = new Dictionary<Tuple<MemberInfo, object>, int>();
            gameObjects = new List<Tuple<MemberInfo, object>>();
            foreach (Component c in toClone.GetComponents<Component>())
            {
                if (clone.GetComponent(c.GetType()) == null)
                {
                    clone.AddComponent(c.GetType());
                }
                foreach (PropertyInfo inf in c.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                {
                    if (inf.CanWrite && inf.CanRead)
                    {
                        try
                        {
                            object val = inf.GetValue(c, new object[0]);
                            bool overrideSet = false;
                            if (val is Component)
                            {
                                if (ultimateParent.GetComponentsInChildren<Component>().ToList().Contains(val as Component))
                                {
                                    componentsInChildren.Add(new Tuple<MemberInfo, object>(inf, clone.GetComponent(c.GetType())), ultimateParent.GetComponentsInChildren<Component>().ToList().IndexOf((val as Component)));
                                    overrideSet = true;
                                }
                            }
                            else if (val is GameObject go)
                            {
                                if (ultimateParent.transform.GetChildObjects().Contains(val as GameObject))
                                {
                                    gameObjectsInChildren.Add(new Tuple<MemberInfo, object>(inf, clone.GetComponent(c.GetType())), ultimateParent.transform.GetChildObjects().IndexOf(val as GameObject));
                                    overrideSet = true;
                                }
                                else if (go == toClone.gameObject)
                                {
                                    gameObjects.Add(new Tuple<MemberInfo, object>(inf, clone.GetComponent(c.GetType())));
                                }
                            }
                            if (!overrideSet)
                            {
                                inf.SetValue(clone.GetComponent(c.GetType()), val, new object[0]);
                            }
                        }
                        catch { }
                    }
                }
                foreach (FieldInfo inf in c.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                {
                    object val = inf.GetValue(c);
                    bool overrideSet = false;
                    if (val is Component)
                    {
                        if (ultimateParent.GetComponentsInChildren<Component>().ToList().Contains(val as Component))
                        {
                            componentsInChildren.Add(new Tuple<MemberInfo, object>(inf, clone.GetComponent(c.GetType())), ultimateParent.GetComponentsInChildren<Component>().ToList().IndexOf((val as Component)));
                            overrideSet = true;
                        }
                    }
                    else if (val is GameObject go)
                    {
                        if (ultimateParent.transform.GetChildObjects().Contains(val as GameObject))
                        {
                            gameObjectsInChildren.Add(new Tuple<MemberInfo, object>(inf, clone.GetComponent(c.GetType())), ultimateParent.transform.GetChildObjects().IndexOf(val as GameObject));
                            overrideSet = true;
                        }
                        else if (go == toClone.gameObject)
                        {
                            gameObjects.Add(new Tuple<MemberInfo, object>(inf, clone.GetComponent(c.GetType())));
                        }
                    }
                    if (!overrideSet)
                    {
                        inf.SetValue(clone.GetComponent(c.GetType()), val);
                    }
                }
                foreach (Type inter in c.GetType().GetInterfaces())
                {
                    foreach (PropertyInfo inf in inter.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                    {
                        if (inf.CanWrite && inf.CanRead)
                        {
                            try
                            {
                                object val = inf.GetValue(c, new object[0]);
                                bool overrideSet = false;
                                if (val is Component)
                                {
                                    if (ultimateParent.GetComponentsInChildren<Component>().ToList().Contains(val as Component))
                                    {
                                        componentsInChildren.Add(new Tuple<MemberInfo, object>(inf, clone.GetComponent(c.GetType())), ultimateParent.GetComponentsInChildren<Component>().ToList().IndexOf((val as Component)));
                                        overrideSet = true;
                                    }
                                }
                                else if (val is GameObject go)
                                {
                                    if (ultimateParent.transform.GetChildObjects().Contains(val as GameObject))
                                    {
                                        gameObjectsInChildren.Add(new Tuple<MemberInfo, object>(inf, clone.GetComponent(c.GetType())), ultimateParent.transform.GetChildObjects().IndexOf(val as GameObject));
                                        overrideSet = true;
                                    }
                                    else if (go == toClone.gameObject)
                                    {
                                        gameObjects.Add(new Tuple<MemberInfo, object>(inf, clone.GetComponent(c.GetType())));
                                    }
                                }
                                if (!overrideSet)
                                {
                                    inf.SetValue(clone.GetComponent(c.GetType()), val, new object[0]);
                                }
                            }
                            catch { }
                        }
                    }
                }
            }
            foreach (Transform child in toClone.transform)
            {
                GameObject childClone = CloneChild(child.gameObject, clone, out var cip, out var goip, out var gos);
                componentsInChildren.AddRange(cip);
                gameObjectsInChildren.AddRange(goip);
                gameObjects.AddRange(gos);
                childClone.transform.parent = clone.transform;
                childClone.transform.localPosition = child.localPosition;
                childClone.transform.localRotation = child.localRotation;
                childClone.transform.localScale = child.localScale;
            }
            return clone;
        }

        /// <summary>
        /// If PrefabAPI isn't initialized, returns an empty list. If it is, returns the list with all prefabs built with prefabapi.
        /// </summary>
        public static List<GameObject> BuiltPrefabs
        {
            get
            {
                if(m_builtObjects != null)
                {
                    return m_builtObjects;
                }
                return new List<GameObject>();
            }
        }

        private static bool m_initialized;
        private static int m_bundlesBuilt;
        private static List<AssetBundle> m_assetBundles;
        private static List<GameObject> m_builtObjects;
    }
}
