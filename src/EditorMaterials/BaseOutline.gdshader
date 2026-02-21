shader_type spatial;
render_mode blend_mix, depth_draw_never, cull_back, unshaded;

uniform vec4 icon_color : source_color = vec4(1.0, 1.0, 1.0, 1.0);
uniform vec4 outline_color : source_color = vec4(1.0, 0.0, 0.0, 1.0);
uniform sampler2D texture_albedo : source_color, filter_linear, repeat_disable;
uniform float outline_width : hint_range(0.0, 0.5, 0.001) = 0.05;
uniform float icon_scale : hint_range(0.1, 1.0, 0.01) = 0.7;

varying vec2 local_uv;

void vertex() {
    MODELVIEW_MATRIX = VIEW_MATRIX * mat4(
        INV_VIEW_MATRIX[0],
        INV_VIEW_MATRIX[1],
        INV_VIEW_MATRIX[2],
        MODEL_MATRIX[3]
    );
    local_uv = vec2(VERTEX.x + 0.5, -VERTEX.y + 0.5);
}

void fragment() {
    vec2 centered = (local_uv - 0.5) / icon_scale + 0.5;
    bool outside_icon = centered.x < 0.0 || centered.x > 1.0 ||
                        centered.y < 0.0 || centered.y > 1.0;

    vec4 albedo_tex = outside_icon ? vec4(0.0) : texture(texture_albedo, centered);

    float edge = min(min(local_uv.x, 1.0 - local_uv.x), min(local_uv.y, 1.0 - local_uv.y));
    bool is_border = edge < outline_width;

    vec3 final_color = mix(icon_color.rgb * albedo_tex.rgb, outline_color.rgb, float(is_border));
    float final_alpha = is_border ? outline_color.a : albedo_tex.a;

    ALBEDO = final_color;
    ALPHA = final_alpha;
}