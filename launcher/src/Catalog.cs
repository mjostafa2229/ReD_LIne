namespace UniLauncher;

/// One graphics setting of the runner's settings.ini. Preset holds its value for
/// Extreme Low, Low, Medium, High, Ultra ("default" leaves the game's own).
public sealed record Setting(string Group, string Key, string Label, string[] Choices, string[]? Preset = null);

public static class Catalog
{
    public static readonly string[] PresetNames = { "Extreme Low", "Low", "Medium", "High", "Ultra", "Custom" };
    public const int Custom = 5;

    static readonly string[] Quality = { "low", "medium", "high", "ultra" };
    static readonly string[] Switch = { "off", "on" };
    static readonly string[] Scale = { "0.25", "0.5", "0.75", "1", "1.5", "2", "4" };
    static string[] P(string xl, string l, string m, string h, string u) => new[] { xl, l, m, h, u };
    static Setting Q(string group, string key, string label) => new(group, key, label, Quality, P("low", "low", "medium", "high", "ultra"));
    static Setting S(string group, string key, string label) => new(group, key, label, Switch, P("off", "off", "on", "on", "on"));
    // Extreme Low takes the shortest distance (the first choice); the others keep the game's own.
    static Setting Tex(string key, string label, string[] choices) => new("Texture distance", key, label, choices, P(choices[0], "default", "default", "default", "default"));

    public static readonly Setting[] All =
    {
        // Picked by the player, never by a preset.
        new("Display", "resolution", "Output resolution", new[] { "1280x720", "1664x936", "1920x1080", "2560x1440", "3440x1440", "3840x2160", "5120x1440" }),
        new("Display", "upscaler", "Upscaler", new[] { "fsr", "dlss", "off" }),
        new("Display", "upscaler_mode", "Render size (upscaler)", new[] { "native", "ultra quality", "quality", "balanced", "performance", "ultra performance" },
            P("performance", "balanced", "balanced", "quality", "quality")),
        new("Display", "upscaler_sharpening", "Sharpening", new[] { "off", "0.1", "0.2", "0.3", "0.4", "0.5", "0.6", "0.7", "0.8", "0.9", "1" }),
        new("Display", "frame_generation", "Frame generation", new[] { "off", "2x", "3x", "4x" }),
        new("Display", "frame_generator", "Frame generator", new[] { "fsr", "dlss", "mvfg" }),
        new("Display", "reflex", "NVIDIA Reflex", new[] { "off", "on", "boost" }),
        S("Display", "motion_blur", "Motion blur"),
        new("Display", "gamma", "Gamma", Enumerable.Range(0, 31).Select(i => i.ToString()).ToArray()),

        new("Textures", "texture_detail", "Streamed texture detail", new[] { "full", "1 level down", "2 levels down" }, P("2 levels down", "1 level down", "full", "full", "full")),
        Q("Textures", "texture_streaming_quality", "Texture streaming"),
        Q("Textures", "ped_max_texture_quality", "People textures"),
        Q("Textures", "ped_prop_max_texture_quality", "People's items textures"),
        Q("Textures", "vehicle_max_texture_quality", "Vehicle textures"),
        Q("Textures", "weapon_max_texture_quality", "Weapon textures"),
        new("Textures", "decoration_resolution_shift", "Decoration texture reduction", new[] { "0", "1", "2", "3" }, P("2", "1", "0", "0", "0")),
        new("Textures", "manual_mip_bias", "Texture blur bias", new[] { "-2", "-1", "-0.5", "0", "0.5", "1" }, P("0", "0", "0", "0", "0")),
        new("Textures", "max_tex_upgrades_per_frame", "Texture loads per frame", new[] { "1", "2", "5", "10", "20", "40" }, P("default", "default", "default", "default", "default")),

        Q("Shadows", "directional_shadow_quality", "Sun shadows"),
        Q("Shadows", "local_shadow_quality", "Lamp shadows"),
        new("Shadows", "directional_screen_space_shadow_quality", "Sun contact shadows", new[] { "0", "1", "2", "3" }, P("0", "0", "1", "2", "3")),
        new("Shadows", "world_height_shadow_quality", "Terrain shadows", new[] { "0", "1", "2", "3" }, P("0", "0", "1", "2", "3")),
        Q("Shadows", "shadow_soft_shadows", "Soft shadows"),
        Q("Shadows", "shadow_grass_shadows", "Grass shadows"),
        Q("Shadows", "shadow_alpha_shadow_quality", "See-through shadows"),
        S("Shadows", "shadow_alpha_tinted_shadows", "Tinted shadows"),
        S("Shadows", "shadow_long_shadows", "Long shadows"),
        S("Shadows", "shadow_particle_shadows", "Particle shadows"),

        Q("Lighting and reflections", "lighting_quality", "Lighting"),
        Q("Lighting and reflections", "global_illumination_quality", "Bounce lighting"),
        Q("Lighting and reflections", "reflection_quality", "Reflections"),
        Q("Lighting and reflections", "mirror_quality", "Mirrors"),
        new("Lighting and reflections", "ssro_sample_count", "Screen-space samples", new[] { "1", "2", "4", "8" }, P("1", "2", "2", "4", "8")),
        new("Lighting and reflections", "lens_flares_screen_res_div_exponent", "Lens flare reduction", new[] { "0", "1", "2", "3", "4" }, P("3", "2", "1", "0", "0")),
        Q("Lighting and reflections", "subsurface_scatter_quality", "Skin lighting"),
        Q("Lighting and reflections", "alpha_transmission", "Light through leaves and cloth"),
        Q("Lighting and reflections", "timecycle_quality", "Time-of-day effects"),

        Q("Ray tracing", "rt_directional_shadows", "Ray-traced sun shadows"),
        Q("Ray tracing", "rt_local_shadows", "Ray-traced lamp shadows"),
        S("Ray tracing", "rt_lod_light_shadows", "Ray-traced distant light shadows"),
        S("Ray tracing", "rt_dynamic_shadows", "Ray-traced moving-object shadows"),
        Q("Ray tracing", "bvh_quality", "Ray-tracing detail"),

        new("World detail", "lod_scale", "Object detail distance", Scale, P("0.5", "0.75", "1", "1.5", "2")),
        new("World detail", "grass_lod", "Grass distance", Scale, P("0.25", "0.5", "0.75", "1", "2")),
        new("World detail", "small_cull_threshold", "Hide small objects below", new[] { "0", "0.5", "1", "2", "4" }, P("1", "1", "1", "0.5", "0")),
        new("World detail", "vehicle_hd_count", "High-detail vehicles", new[] { "0", "1", "2", "3", "4", "6", "8" }, P("1", "2", "4", "6", "8")),
        // Need runner build red-line-v131 or newer (larpcity/larp PR #2563); game build 1.0.2.1 only.
        new("World detail", "draw_scale", "Draw distance scale", new[] { "20%", "30%", "40%", "50%", "60%", "70%", "80%", "90%", "100%", "125%", "150%" }, P("60%", "80%", "default", "default", "default")),
        new("World detail", "crowd_density", "Crowd density", new[] { "0%", "10%", "25%", "40%", "50%", "65%", "75%", "85%", "100%", "125%", "150%" }, P("50%", "75%", "default", "default", "default")),
        new("World detail", "traffic_density", "Traffic density", new[] { "0%", "10%", "25%", "40%", "50%", "65%", "75%", "85%", "100%", "125%", "150%" }, P("50%", "75%", "default", "default", "default")),
        new("World detail", "vehicle_lod_bias", "Vehicle detail bias", new[] { "-1", "-0.5", "0", "0.5", "1" }),
        Q("World detail", "tree_quality", "Trees"),
        Q("World detail", "imposter_quality", "Distant stand-ins"),
        Q("World detail", "tessellation", "Tessellation"),
        S("World detail", "tree_tessellation_enabled", "Tree tessellation"),
        Q("World detail", "pom_quality", "Surface depth"),
        Q("World detail", "decal_quality", "Decals"),
        Q("World detail", "deepsurface_quality", "Deforming ground"),
        S("World detail", "damage_models_enabled", "Damage models"),

        Q("Effects", "particle_quality", "Particles"),
        Q("Effects", "volumetrics_quality", "Fog and light shafts"),
        Q("Effects", "volumetrics_lighting_quality", "Fog lighting"),
        new("Effects", "volumetrics_raymarch_resolution_unclamped", "Full-resolution fog", Switch, P("off", "off", "off", "off", "on")),
        Q("Effects", "fur_display_quality", "Fur"),
        Q("Effects", "hair_gpu_memory_budget", "Hair memory"),
        Q("Effects", "hair_simulation_quality", "Hair physics"),

        Q("Water", "water_quality", "Water"),
        Q("Water", "water_lighting_quality", "Water lighting"),
        Q("Water", "water_simulation_quality", "Water movement"),
        Q("Water", "water_surface_wave_sim_quality", "Waves"),
        Q("Water", "water_tessellation_quality", "Water tessellation"),
        S("Water", "water_reflection_ssr", "Water screen reflections"),
        new("Water", "water_reflection_res_x", "Water reflection width", new[] { "256", "512", "1024", "2048" }, P("256", "512", "512", "1024", "2048")),
        new("Water", "water_reflection_res_y", "Water reflection height", new[] { "128", "256", "512", "1024" }, P("128", "256", "256", "512", "1024")),

        Tex("tex_lod_scale_global", "All textures", Scale),
        Tex("tex_lod_scale_mat_high", "High-detail materials", new[] { "0.0625", "0.125", "0.1875", "0.25", "0.375", "0.5", "1" }),
        Tex("tex_lod_scale_mat_med", "Medium-detail materials", new[] { "0.125", "0.25", "0.375", "0.5", "0.75", "1", "2" }),
        Tex("tex_lod_scale_mat_low", "Low-detail materials", Scale),
        Tex("tex_lod_scale_buildings", "Buildings", Scale),
        Tex("tex_lod_scale_objects", "Objects", Scale),
        Tex("tex_lod_scale_hd", "High-detail models", Scale),
        Tex("tex_lod_scale_orphan_hd", "Lone high-detail models", Scale),
        Tex("tex_lod_scale_lod", "Distant models", new[] { "0.5", "1", "1.5", "2", "3", "4", "8" }),
        Tex("tex_lod_scale_slod1", "Far models 1", new[] { "1", "2", "3", "4", "6", "8", "16" }),
        Tex("tex_lod_scale_slod2", "Far models 2", new[] { "2", "4", "6", "8", "12", "16", "32" }),
        Tex("tex_lod_scale_slod3", "Far models 3", new[] { "4", "8", "12", "16", "24", "32", "64" }),
        Tex("tex_lod_scale_slod4", "Far models 4", new[] { "8", "16", "24", "32", "48", "64", "128" }),

        S("Advanced", "async_compute_enabled", "Async compute"),
        S("Advanced", "transfer_queues_enabled", "Transfer queues"),
        new("Advanced", "vrs_enabled", "Variable-rate shading", Switch, P("off", "off", "off", "off", "off")),
        new("Advanced", "map_msaa", "Map anti-aliasing", Switch, P("off", "off", "on", "on", "on")),
        new("Advanced", "taa", "Game anti-aliasing (unused with upscaler)", new[] { "0", "1", "2" }),
    };

    /// The values a preset sets; player-picked settings (no preset) are not in it.
    public static Dictionary<string, string> Preset(int level)
    {
        var values = All.Where(s => s.Preset != null).ToDictionary(s => s.Key, s => s.Preset![level]);
        // Switches that only speed things up stay on at every level.
        values["async_compute_enabled"] = "on";
        values["transfer_queues_enabled"] = "on";
        return values;
    }
}
