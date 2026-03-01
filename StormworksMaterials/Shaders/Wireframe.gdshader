shader_type spatial;
render_mode wireframe, cull_disabled, unshaded;

uniform vec4 albedo = vec4(0.0,0.0,0.0,1.0);


void fragment() {
	ALBEDO = albedo.rgb;
	ALPHA = albedo.a;
}