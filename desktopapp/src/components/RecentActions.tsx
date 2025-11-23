import React, { useState, useEffect, useRef } from 'react';
import { 
  Folder, MoreHorizontal, Wrench, File, Folder as FolderIcon
} from 'lucide-react';
import { 
  SiSlack, SiGooglechrome, SiAdobe, SiNotion, SiSpotify, SiZoom, SiFigma, 
  SiGithub, SiGitlab, SiTrello, SiDropbox, SiDiscord, SiPostman, SiDocker, SiBrave
} from 'react-icons/si';
import { 
  FaFileExcel, FaEnvelope, FaUsers, FaCalendarAlt, FaTerminal, 
  FaFolder, FaSafari, FaRegEdit, FaRegComments, FaRegImage, FaBolt
} from 'react-icons/fa';
import { VscVscode } from 'react-icons/vsc';

interface RecentActionsProps {
  onRepair?: (actionName: string, icon: React.ReactNode) => void;
}

const ICON_MAPPING: Record<string, React.ReactNode> = {
  'slack': <SiSlack className="w-full h-full text-[#E01E5A]" />,
  'excel': <FaFileExcel className="w-full h-full text-[#217346]" />,
  'chrome': <SiGooglechrome className="w-full h-full text-[#4285F4]" />,
  'google chrome': <SiGooglechrome className="w-full h-full text-[#4285F4]" />,
  'vscode': <VscVscode className="w-full h-full text-[#007ACC]" />,
  'code': <VscVscode className="w-full h-full text-[#007ACC]" />,
  'visual studio code': <VscVscode className="w-full h-full text-[#007ACC]" />,
  'photoshop': <SiAdobe className="w-full h-full text-[#31A8FF]" />,
  'adobe photoshop': <SiAdobe className="w-full h-full text-[#31A8FF]" />,
  'outlook': <FaEnvelope className="w-full h-full text-[#0078D4]" />,
  'microsoft outlook': <FaEnvelope className="w-full h-full text-[#0078D4]" />,
  'teams': <FaUsers className="w-full h-full text-[#6264A7]" />,
  'microsoft teams': <FaUsers className="w-full h-full text-[#6264A7]" />,
  'calendar': <FaCalendarAlt className="w-full h-full text-[#EA4335]" />,
  'notion': <SiNotion className="w-full h-full text-white" />,
  'spotify': <SiSpotify className="w-full h-full text-[#1DB954]" />,
  'zoom': <SiZoom className="w-full h-full text-[#2D8CFF]" />,
  'zoom.us': <SiZoom className="w-full h-full text-[#2D8CFF]" />,
  'figma': <SiFigma className="w-full h-full text-[#F24E1E]" />,
  'github': <SiGithub className="w-full h-full text-white" />,
  'gitlab': <SiGitlab className="w-full h-full text-[#FC6D26]" />,
  'trello': <SiTrello className="w-full h-full text-[#0079BF]" />,
  'dropbox': <SiDropbox className="w-full h-full text-[#0061FF]" />,
  'terminal': <FaTerminal className="w-full h-full text-[#4EAA25]" />,
  'iterm': <FaTerminal className="w-full h-full text-white" />,
  'iterm2': <FaTerminal className="w-full h-full text-white" />,
  'finder': <FaFolder className="w-full h-full text-[#3FA9F5]" />,
  'safari': <FaSafari className="w-full h-full text-[#006CFF]" />,
  'notes': <FaRegEdit className="w-full h-full text-[#FFCC00]" />,
  'messages': <FaRegComments className="w-full h-full text-[#34C759]" />,
  'photos': <FaRegImage className="w-full h-full text-[#FF3B30]" />,
  'premiere': <SiAdobe className="w-full h-full text-[#9999FF]" />,
  'adobe premiere pro': <SiAdobe className="w-full h-full text-[#9999FF]" />,
  'discord': <SiDiscord className="w-full h-full text-[#5865F2]" />,
  'postman': <SiPostman className="w-full h-full text-[#FF6C37]" />,
  'docker': <SiDocker className="w-full h-full text-[#2496ED]" />,
  'docker desktop': <SiDocker className="w-full h-full text-[#2496ED]" />,
  'newapp': <FaBolt className="w-full h-full text-yellow-400" />,
  'cursor': <VscVscode className="w-full h-full text-white" />, // Cursor is VS Code fork
  'brave': <SiBrave className="w-full h-full text-[#FF1B2D]" />,
  'bravebrowser': <SiBrave className="w-full h-full text-[#FF1B2D]" />,
};

// Helper to log supported apps
export const getSupportedApps = () => Object.keys(ICON_MAPPING).sort();

const getAppIcon = (appName: string): React.ReactNode => {
  const normalizedName = appName.toLowerCase().trim();
  return ICON_MAPPING[normalizedName] || <FolderIcon className="w-full h-full text-logi-teal" />;
};

const RecentActions = ({ onRepair }: RecentActionsProps) => {
  const [activeMenu, setActiveMenu] = useState<string | null>(null);
  const menuRef = useRef<HTMLDivElement>(null);

  // Close menu when clicking outside
  useEffect(() => {
    const handleClickOutside = (event: MouseEvent) => {
      if (menuRef.current && !menuRef.current.contains(event.target as Node)) {
        setActiveMenu(null);
      }
    };

    document.addEventListener('mousedown', handleClickOutside);
    return () => {
      document.removeEventListener('mousedown', handleClickOutside);
    };
  }, []);

  const handleMenuClick = (e: React.MouseEvent, actionId: string) => {
    e.stopPropagation();
    setActiveMenu(activeMenu === actionId ? null : actionId);
  };

  // Update handleActionClick to pass icon
  const handleActionClick = (action: string, actionName: string, icon: React.ReactNode) => {
    console.log(`Action clicked: ${action} for ${actionName}`);
    if (action === 'Repair' && onRepair) {
      onRepair(actionName, icon);
    }
    setActiveMenu(null);
  };

  const [apps, setApps] = useState<Array<{
    name: string;
    icon: React.ReactNode;
    actions: string[];
  }>>([]);

  useEffect(() => {
    // Helper to format app name (CamelCase to Title Case)
const DISPLAY_NAME_OVERRIDES: Record<string, string> = {
  'GitHub': 'GitHub',
  'GitLab': 'GitLab',
  'VSCode': 'VS Code',
  'PowerPoint': 'PowerPoint',
  'OneDrive': 'OneDrive',
  'iTerm': 'iTerm',
  'iTerm2': 'iTerm2',
  'BraveBrowser': 'Brave Browser', // Explicit override just in case
};

const formatAppName = (name: string): string => {
  // Check overrides first
  if (DISPLAY_NAME_OVERRIDES[name]) return DISPLAY_NAME_OVERRIDES[name];
  
  // If name contains spaces, assume it's already formatted
  if (name.includes(' ')) return name;
  
  // Insert space before capital letters, but not the first one
  return name.replace(/([A-Z])/g, ' $1').trim();
};

const loadPlugins = async () => {
  try {
    const plugins = await window.electronAPI.getPlugins();
    const mappedApps = plugins.map(plugin => ({
      name: formatAppName(plugin.name),
      icon: getAppIcon(plugin.name), // Keep original name for icon lookup (it normalizes internally)
      actions: plugin.actions.map(a => a.name)
    }));
    setApps(mappedApps);
  } catch (error) {
    console.error('Failed to load plugins:', error);
  }
};
    loadPlugins();

    window.electronAPI.onPluginsUpdated((plugins) => {
      const mappedApps = plugins.map(plugin => ({
        name: formatAppName(plugin.name),
        icon: getAppIcon(plugin.name),
        actions: plugin.actions.map(a => a.name)
      }));
      setApps(mappedApps);
    });

    console.log('Supported Apps:', getSupportedApps().join(', '));
  }, []);

  return (
    <div className="h-full bg-logi-surface border-l border-white/5 flex flex-col">
      <div className="p-4 border-b border-white/5">
        <h2 className="text-xs font-bold text-logi-subtext tracking-widest uppercase">Recent Actions</h2>
      </div>
      
      <div className="flex-1 overflow-y-auto p-2 space-y-4 scrollbar-thin scrollbar-thumb-white/10 scrollbar-track-transparent">
        {apps.map((app) => (
          <div key={app.name} className="space-y-1">
            <div className="flex items-center gap-2 px-2 py-1 text-logi-subtext hover:text-white transition-colors cursor-pointer group">
              <Folder className="w-3 h-3 group-hover:text-logi-teal transition-colors" />
              <span className="font-medium text-xs uppercase tracking-wider">{app.name}</span>
            </div>
            
            <div className="space-y-0.5 pl-2">
              {app.actions.map((action, idx) => {
                const actionId = `${app.name}-${idx}`;
                const isMenuOpen = activeMenu === actionId;

                return (
                  <div 
                    key={idx}
                    className="group relative flex items-center gap-2 p-2 rounded-md hover:bg-white/5 cursor-pointer transition-all border border-transparent hover:border-white/5"
                  >
                    <div className="w-5 h-5 p-1 rounded bg-white/5 group-hover:bg-white/10 transition-colors flex items-center justify-center">
                      {app.icon}
                    </div>
                    <div className="flex-1 min-w-0">
                      {/* Increased text size from text-xs to text-sm */}
                      <p className="text-sm text-gray-400 group-hover:text-white truncate transition-colors">
                        {action}
                      </p>
                    </div>
                    
                    <button
                      onClick={(e) => handleMenuClick(e, actionId)}
                      className={`p-1 rounded hover:bg-white/10 transition-colors ${isMenuOpen ? 'opacity-100' : 'opacity-0 group-hover:opacity-100'}`}
                    >
                      <MoreHorizontal className="w-3 h-3 text-logi-subtext" />
                    </button>

                    {isMenuOpen && (
                      <div 
                        ref={menuRef}
                        className="absolute right-0 top-full mt-1 w-48 bg-[#2B2D31] border border-white/10 rounded-lg shadow-xl z-50 overflow-hidden animate-in fade-in zoom-in-95 duration-100"
                        style={{ top: '24px', right: '8px' }}
                      >
                        <div className="p-1">
                          <button 
                            onClick={(e) => { e.stopPropagation(); handleActionClick('Repair', action, app.icon); }}
                            className="w-full flex items-center gap-2 px-3 py-2 text-xs text-gray-300 hover:text-white hover:bg-white/5 rounded-md transition-colors text-left"
                          >
                            <Wrench className="w-3 h-3" />
                            Repair
                          </button>
                          <button 
                            onClick={(e) => { e.stopPropagation(); handleActionClick('Show in Filesystem', action, app.icon); }}
                            className="w-full flex items-center gap-2 px-3 py-2 text-xs text-gray-300 hover:text-white hover:bg-white/5 rounded-md transition-colors text-left"
                          >
                            <File className="w-3 h-3" />
                            Show in Filesystem
                          </button>
                        </div>
                      </div>
                    )}
                  </div>
                );
              })}
            </div>
          </div>
        ))}
      </div>
    </div>
  );
};

export default RecentActions;
