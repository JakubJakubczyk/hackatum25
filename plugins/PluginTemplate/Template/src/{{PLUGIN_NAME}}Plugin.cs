namespace Loupedeck.{{PLUGIN_NAME}}Plugin
{
    using System;

    // This class contains the plugin-level logic of the Loupedeck plugin.

    public class {{PLUGIN_NAME}}Plugin : Plugin
    {
        // Gets a value indicating whether this is an API-only plugin.
        public override Boolean UsesApplicationApiOnly => false;

        // Gets a value indicating whether this is a Universal plugin or an Application plugin.
        public override Boolean HasNoApplication => false;

        // Initializes a new instance of the plugin class.
        public {{PLUGIN_NAME}}Plugin()
        {
            // Initialize the plugin log.
            PluginLog.Init(this.Log);

            // Initialize plugin resources.
            PluginResources.Init(this.Assembly);
        }
    }
}
