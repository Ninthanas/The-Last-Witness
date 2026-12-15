using UnityEngine;
namespace TLW {
[DisallowMultipleComponent]
public sealed class OfficeTarget : MonoBehaviour {
    public string Id {get; private set;}
    public void Bind(string id) { Id=id; }
}
}
