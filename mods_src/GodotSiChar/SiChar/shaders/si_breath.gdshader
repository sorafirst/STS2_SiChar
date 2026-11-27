shader_type canvas_item;
// 祀：单图伪动画。不需要任何帧序列——呼吸靠纵向微伸缩，裙摆/尾巴靠下半身 UV 横摆，头发单独一层低频摆。
// 权重全部用 smoothstep 软过渡，避免在身体/裙摆交界处出现剪切线。

uniform float breath_speed = 0.34;   // 每秒呼吸周期
uniform float breath_amp = 0.0045;   // 纵向伸缩幅度（UV），0.0045 ≈ 4px / 960px 图

uniform float sway_amp = 0.0040;     // 下半身横摆幅度
uniform float sway_speed = 0.26;
uniform float sway_y_start = 0.52;   // 从这里开始有权重（腰以下）
uniform float sway_y_end = 0.985;

uniform float hair_amp = 0.0070;     // 头发横摆幅度
uniform float hair_center = 0.28;    // 头发区 UV x 中心
uniform float hair_width = 0.21;
uniform float hair_y_top = 0.18;
uniform float hair_y_bot = 0.62;

uniform float motion = 1.0;          // 0 = 完全静止（排查用），1 = 正常摆动
uniform float bright = 1.0;          // 线性提亮系数，游戏内渲染实测比原图暗约 18%
uniform float gamma = 1.0;           // <1 抬暗部（保亮部），>1 压暗部

void fragment() {
	vec2 uv = UV;

	// 呼吸：以脚底(y=0.98)为锚点做纵向伸缩，胸腔起伏，落脚不动
	float breath = 1.0 + breath_amp * sin(TIME * 6.2831853 * breath_speed) * motion;
	uv.y = 0.98 - (0.98 - uv.y) / breath;

	// 下半身横摆：越靠近脚踝权重越大
	float wlow = smoothstep(sway_y_start, sway_y_end, uv.y);
	float s1 = sin(TIME * 6.2831853 * sway_speed + uv.y * 7.5);
	uv.x += wlow * s1 * sway_amp * motion;

	// 头发：x/y 双向软权重，低频、相位滞后于身体
	float wx = 1.0 - smoothstep(0.0, hair_width, abs(uv.x - hair_center));
	float wy = smoothstep(hair_y_top, hair_y_top + 0.12, uv.y)
	         * (1.0 - smoothstep(hair_y_bot - 0.12, hair_y_bot, uv.y));
	float s2 = sin(TIME * 6.2831853 * sway_speed * 0.55 + uv.y * 4.5 + 1.2);
	uv.x += wx * wy * s2 * hair_amp * motion;

	// 边界外采样回退到本像素，防止透明边缘被拉出一圈鬼影
	vec4 c;
	if (uv.x < 0.0 || uv.x > 1.0 || uv.y < 0.0 || uv.y > 1.0) {
		c = texture(TEXTURE, UV);
	} else {
		c = texture(TEXTURE, uv);
	}
	c.rgb = pow(clamp(c.rgb * bright, vec3(0.0), vec3(1.0)), vec3(gamma));
	COLOR = c * COLOR;
}
