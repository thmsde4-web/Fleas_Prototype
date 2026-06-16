using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "TagDatabase", menuName = "Chineur/TagDatabase")]
public class TagDatabase : ScriptableObject
{
    public List<TagCategory> categories = new List<TagCategory>();

    public TagCategory GetCategoryForTag(string tag)
    {
        tag = tag.ToLower();
        foreach (TagCategory cat in categories)
            foreach (string t in cat.tags)
                if (t.ToLower() == tag)
                    return cat;
        return null;
    }
}

[System.Serializable]
public class TagCategory
{
    public string categoryName;
    public Color color = Color.white;
    public List<string> tags = new List<string>();
}