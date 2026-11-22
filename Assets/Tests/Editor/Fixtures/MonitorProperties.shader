// Test-only material property surface. Not a game shader and never used in live rendering.
Shader "Hidden/UmaViewerTests/MonitorProperties"
{
    Properties
    {
        _MainTex("Main",2D)="white"{}
        _FadeTex("Fade",2D)="black"{}
        _FilterTex("Filter",2D)="white"{}
        _Named("Named",2D)="white"{}
        _BlendFactor("Blend",Float)=1
        _ColorFade("Fade",Color)=(1,1,1,1)
        _BaseColor("Base",Color)=(0,0,0,0)
        _Alpha("Alpha",Float)=0
        _UVAdjust("UV",Vector)=(1,1,0,0)
        _MonitorWidth("Width",Float)=16
        _MonitorHeight("Height",Float)=9
        _SrcBlend("Source Blend",Float)=1
        _DstBlend("Destination Blend",Float)=0
    }
    SubShader { Pass { Color (1,1,1,1) } }
}
