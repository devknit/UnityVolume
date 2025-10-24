
using UnityEngine;
using UnityEditor;

namespace Knit.Volume
{
	[CustomPropertyDrawer( typeof( BlendShapeTargetAttribute))]
	sealed class BlendShapeTargetDrawer : PropertyDrawer
	{
		public override void OnGUI( Rect position, SerializedProperty property, GUIContent label)
		{
			Mesh sharedMesh = null;
			
			if( property.propertyType == SerializedPropertyType.Integer)
			{
				SkinnedMeshRenderer renderer = property.serializedObject.targetObject switch
				{
					GameObject gameObjecct => gameObjecct.GetComponent<SkinnedMeshRenderer>(),
					Component component => component.GetComponent<SkinnedMeshRenderer>(),
					_ => null
				};
				position.height = EditorGUIUtility.singleLineHeight;
				sharedMesh = renderer?.sharedMesh;
			}
			if( sharedMesh != null)
			{
				var contents = new GUIContent[ sharedMesh.blendShapeCount + 1];
				
				contents[ 0] = new GUIContent( "None");
				
				for( int i0 = 1; i0 < contents.Length; ++i0)
				{
					contents[ i0] = new GUIContent(
						sharedMesh.GetBlendShapeName( i0 - 1));
				}
				EditorGUI.BeginChangeCheck();
				int index = EditorGUI.Popup( position, label, property.intValue + 1, contents);
				if( EditorGUI.EndChangeCheck() != false)
				{
					property.intValue = index - 1;
				}
			}
			else
			{
				EditorGUI.PropertyField( position, property, label);
			}
		}
	}
}
