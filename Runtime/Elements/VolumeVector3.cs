
using UnityEngine;

namespace Knit.Volume
{
	public abstract class VolumeVector3 : VolumeElement
	{
		public VolumeVector3( float timeStart, float valueStart, float timeEnd, float valueEnd)
		{
			x = AnimationCurve.Linear( timeStart, valueStart, timeEnd, valueEnd);
			y = AnimationCurve.Linear( timeStart, valueStart, timeEnd, valueEnd);
			z = AnimationCurve.Linear( timeStart, valueStart, timeEnd, valueEnd);
		}
		public Vector3 GetValue( float time)
		{
			return new Vector3( 
				x.Evaluate( time),
				y.Evaluate( time),
				z.Evaluate( time));
		}
		[SerializeField]
		AnimationCurve x;
		[SerializeField]
		AnimationCurve y;
		[SerializeField]
		AnimationCurve z;
	}
}