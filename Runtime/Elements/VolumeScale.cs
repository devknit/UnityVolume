
namespace Knit.Volume
{
	[UnityEngine.DisallowMultipleComponent]
	public sealed class VolumeScale : VolumeVector3
	{
		public VolumeScale() : base( 0, 1, 1, 1)
		{
		}
		protected internal override void Evaluate( float t)
		{
			transform.localScale = GetValue( t);
		}
	#if UNITY_EDITOR
		protected internal override int PropertyOrder
		{
			get{ return 3; }
		}
	#endif
	}
}
