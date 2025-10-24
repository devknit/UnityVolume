
using UnityEngine;

namespace Knit.Volume
{
	public abstract class VolumeElement : MonoBehaviour
	{
		protected internal abstract void Evaluate( float t);
	#if UNITY_EDITOR
		protected internal abstract int PropertyOrder{ get; }
	#endif
	}
}
