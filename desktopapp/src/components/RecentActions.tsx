import React, { useState, useEffect, useRef } from 'react';
import { 
  Folder, Slack, FileSpreadsheet, MoreHorizontal, Chrome, Code, Palette, Mail, 
  MessageSquare, Calendar, FileText, Music, Video, Package, Database, Terminal,
  Figma, Github, Gitlab, Trello, Zap, Cloud, HardDrive, Folder as FolderIcon,
  Image, Film, Headphones, Mic, Camera, Printer, Monitor, Smartphone, Tablet,
  Globe, Search, Settings, Download, Upload, Share2, Edit, Trash2, Archive,
  BookOpen, Bookmark, Clock, Bell, Star, Heart, Flag, Tag, Filter, Layout,
  Grid, List, Table, BarChart, PieChart, TrendingUp, Activity, Cpu, Server,
  Wifi, Bluetooth, Battery, Power, Lock, Unlock, Eye, EyeOff, User, Users,
  UserPlus, MessageCircle, Send, Paperclip, Link, ExternalLink, Copy, Clipboard,
  Wrench, File
} from 'lucide-react';

interface RecentActionsProps {
  onRepair?: (actionName: string, icon: React.ReactNode) => void;
}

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

  const apps = [
    {
      name: 'Slack',
      icon: <Slack className="w-full h-full text-[#E01E5A]" />,
      actions: ['Send daily standup', 'Update status', 'Check mentions']
    },
    {
      name: 'Excel',
      icon: <FileSpreadsheet className="w-full h-full text-[#217346]" />,
      actions: ['Format as table', 'Freeze top row', 'Create pivot table']
    },
    {
      name: 'Chrome',
      icon: <Chrome className="w-full h-full text-[#4285F4]" />,
      actions: ['New incognito window', 'Clear browsing data', 'Bookmark page']
    },
    {
      name: 'VS Code',
      icon: <Code className="w-full h-full text-[#007ACC]" />,
      actions: ['Format document', 'Toggle terminal', 'Run build task']
    },
    {
      name: 'Photoshop',
      icon: <Palette className="w-full h-full text-[#31A8FF]" />,
      actions: ['Export as PNG', 'Merge layers', 'Apply sharpen']
    },
    {
      name: 'Outlook',
      icon: <Mail className="w-full h-full text-[#0078D4]" />,
      actions: ['Send weekly report', 'Schedule meeting', 'Mark all read']
    },
    {
      name: 'Teams',
      icon: <MessageSquare className="w-full h-full text-[#6264A7]" />,
      actions: ['Start video call', 'Share screen', 'Send quick reply']
    },
    {
      name: 'Calendar',
      icon: <Calendar className="w-full h-full text-[#EA4335]" />,
      actions: ['Create event', 'Find meeting time', 'Send availability']
    },
    {
      name: 'Notion',
      icon: <FileText className="w-full h-full text-white" />,
      actions: ['Create new page', 'Add to database', 'Export as PDF']
    },
    {
      name: 'Spotify',
      icon: <Music className="w-full h-full text-[#1DB954]" />,
      actions: ['Play focus playlist', 'Like song', 'Skip to next']
    },
    {
      name: 'Zoom',
      icon: <Video className="w-full h-full text-[#2D8CFF]" />,
      actions: ['Start instant meeting', 'Join meeting', 'Schedule meeting']
    },
    {
      name: 'Figma',
      icon: <Figma className="w-full h-full text-[#F24E1E]" />,
      actions: ['Create new frame', 'Export selection', 'Share prototype']
    },
    {
      name: 'GitHub',
      icon: <Github className="w-full h-full text-white" />,
      actions: ['Create pull request', 'Commit changes', 'Push to remote']
    },
    {
      name: 'Trello',
      icon: <Trello className="w-full h-full text-[#0079BF]" />,
      actions: ['Create new card', 'Move to done', 'Add checklist']
    },
    {
      name: 'Dropbox',
      icon: <Cloud className="w-full h-full text-[#0061FF]" />,
      actions: ['Upload file', 'Share folder', 'Create link']
    },
    {
      name: 'Terminal',
      icon: <Terminal className="w-full h-full text-[#4EAA25]" />,
      actions: ['Run npm install', 'Git pull', 'Clear terminal']
    },
    {
      name: 'Finder',
      icon: <FolderIcon className="w-full h-full text-[#3FA9F5]" />,
      actions: ['Open downloads', 'New folder', 'Quick look']
    },
    {
      name: 'Safari',
      icon: <Globe className="w-full h-full text-[#006CFF]" />,
      actions: ['New private window', 'Add to reading list', 'Take screenshot']
    },
    {
      name: 'Notes',
      icon: <Edit className="w-full h-full text-[#FFCC00]" />,
      actions: ['Create new note', 'Add checklist', 'Share note']
    },
    {
      name: 'Messages',
      icon: <MessageCircle className="w-full h-full text-[#34C759]" />,
      actions: ['Send message', 'Start group chat', 'Send reaction']
    },
    {
      name: 'Photos',
      icon: <Image className="w-full h-full text-[#FF3B30]" />,
      actions: ['Create album', 'Edit photo', 'Share to iCloud']
    },
    {
      name: 'Premiere',
      icon: <Film className="w-full h-full text-[#9999FF]" />,
      actions: ['Export video', 'Add transition', 'Apply color grade']
    },
    {
      name: 'Discord',
      icon: <Headphones className="w-full h-full text-[#5865F2]" />,
      actions: ['Join voice channel', 'Send message', 'Screen share']
    },
    {
      name: 'Postman',
      icon: <Send className="w-full h-full text-[#FF6C37]" />,
      actions: ['Send request', 'Save to collection', 'Run tests']
    },
    {
      name: 'Docker',
      icon: <Package className="w-full h-full text-[#2496ED]" />,
      actions: ['Start container', 'Build image', 'View logs']
    }
  ];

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
