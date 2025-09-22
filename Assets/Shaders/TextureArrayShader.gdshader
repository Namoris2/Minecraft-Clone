shader_type spatial;
render_mode unshaded;

uniform sampler2DArray texture_array: filter_nearest, source_color;

void fragment() {
   	vec2 uv = UV;
    float layer = UV2.x;
	vec4 color = texture(texture_array, vec3(uv, layer));
	color.rgb *= COLOR.rgb;

	ALBEDO = color.rgb;
}