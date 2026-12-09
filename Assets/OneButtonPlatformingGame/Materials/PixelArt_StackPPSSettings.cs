// Amplify Shader Editor - Visual Shader Editing Tool
// Copyright (c) Amplify Creations, Lda <info@amplify.pt>
#if UNITY_POST_PROCESSING_STACK_V2
using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

[Serializable]
[PostProcess( typeof( PixelArt_StackPPSRenderer ), PostProcessEvent.AfterStack, "PixelArt_Stack", true )]
public sealed class PixelArt_StackPPSSettings : PostProcessEffectSettings
{
	[Tooltip( "Texture Sample 0" )]
	public FloatParameter _Pixelizer = new FloatParameter { value = 2f };
}

public sealed class PixelArt_StackPPSRenderer : PostProcessEffectRenderer<PixelArt_StackPPSSettings>
{
	public override void Render( PostProcessRenderContext context )
	{
		var sheet = context.propertySheets.Get( Shader.Find( "PixelArt_Stack" ) );
		sheet.properties.SetFloat( "_Pixelizer", settings._Pixelizer );
		context.command.BlitFullscreenTriangle( context.source, context.destination, sheet, 0 );
	}
}
#endif
