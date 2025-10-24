
namespace Knit.Volume
{
	[UnityEngine.DisallowMultipleComponent]
	public sealed class VolumePosition : VolumeVector3
	{
		public VolumePosition() : base( 0, 0, 1, 0)
		{
		}
		protected internal override void Evaluate( float t)
		{
			transform.localPosition = GetValue( t);
		}
	#if UNITY_EDITOR
		protected internal override int PropertyOrder
		{
			get{ return 1; }
		}
	#endif
	}
}
