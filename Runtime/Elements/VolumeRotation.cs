
namespace Knit.Volume
{
	[UnityEngine.DisallowMultipleComponent]
	public sealed class VolumeRotation : VolumeVector3
	{
		public VolumeRotation() : base( 0, 0, 1, 0)
		{
		}
		protected internal override void Evaluate( float t)
		{
			transform.localEulerAngles = GetValue( t);
		}
	#if UNITY_EDITOR
		protected internal override int PropertyOrder
		{
			get{ return 2; }
		}
	#endif
	}
}
