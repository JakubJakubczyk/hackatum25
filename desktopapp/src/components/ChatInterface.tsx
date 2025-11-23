
import React, { useState, useEffect } from 'react';
import { Mic, Sparkles, Code, Mail, Calendar, FileText, MessageSquare, Chrome, Terminal, Music, Check, Search, Loader2 } from 'lucide-react';

interface Particle {
  id: number;
  x: number;
  y: number;
  delay: number;
  duration: number;
  isWarp: boolean;
}

interface ChatInterfaceProps {
  repairMode?: boolean;
  selectedAction?: string | null;
  selectedActionIcon?: React.ReactNode;
  onCloseRepair?: () => void;
}

const ChatInterface = ({ repairMode = false, selectedAction = null, selectedActionIcon = null, onCloseRepair }: ChatInterfaceProps) => {
  const [isListening, setIsListening] = useState(false);
  const [inputText, setInputText] = useState('');
  const [hasStarted, setHasStarted] = useState(false);
  const recognitionRef = React.useRef<any>(null);
  const [backgroundParticles, setBackgroundParticles] = useState<Particle[]>([]);
  const particleIdRef = React.useRef<number>(0);
  const textareaRef = React.useRef<HTMLTextAreaElement>(null);

  // Action Creator State
  const [actionType, setActionType] = useState<'application' | 'general'>('application');
  const [selectedApp, setSelectedApp] = useState<{ name: string; path: string; bundleId?: string } | null>(null);
  const [appSearchQuery, setAppSearchQuery] = useState('');
  const [actionName, setActionName] = useState(''); // New state for Action Name
  const [suggestions, setSuggestions] = useState<Array<{ name: string; description: string }>>([]);
  const [isFetchingSuggestions, setIsFetchingSuggestions] = useState(false);
  const [availableApps, setAvailableApps] = useState<Array<{ name: string; path: string }>>([]);
  const [filteredApps, setFilteredApps] = useState<Array<{ name: string; path: string }>>([]);
  const [showAppList, setShowAppList] = useState(false);
  const [isFetchingApps, setIsFetchingApps] = useState(false);

  // Pipeline Progress State
  const [pipelineStatus, setPipelineStatus] = useState<{
    isRunning: boolean;
    stage: string;
    progress: number;
    logs: string[];
    error?: string;
  }>({
    isRunning: false,
    stage: '',
    progress: 0,
    logs: []
  });

  // Fetch apps on mount
  useEffect(() => {
    const fetchApps = async () => {
      if (window.electronAPI) {
        setIsFetchingApps(true);
        try {
          const apps = await window.electronAPI.getInstalledApps();
          setAvailableApps(apps);
        } catch (error) {
          console.error('Failed to fetch apps:', error);
        } finally {
          setIsFetchingApps(false);
        }
      }
    };
    fetchApps();
  }, []);

  // Filter apps based on search
  useEffect(() => {
    if (appSearchQuery.trim()) {
      const query = appSearchQuery.toLowerCase();
      setFilteredApps(availableApps.filter(app => app.name.toLowerCase().includes(query)));
      setShowAppList(true);
    } else {
      setFilteredApps([]);
      setShowAppList(false);
    }
  }, [appSearchQuery, availableApps]);

  // Handle App Selection
  const handleAppSelect = async (app: { name: string; path: string }) => {
    setAppSearchQuery(app.name);
    setShowAppList(false);

    // Get Bundle ID
    let bundleId;
    if (window.electronAPI) {
      bundleId = await window.electronAPI.getAppBundleId(app.name);
    }

    setSelectedApp({ ...app, bundleId: bundleId || undefined });

    // Fetch suggestions for this app - only if we have bundle ID
    if (!bundleId) {
      console.warn('No bundle ID found for app:', app.name);
      setSuggestions([]);
      return;
    }

    setIsFetchingSuggestions(true);
    try {
      const suggestionsResponse = await fetch('http://localhost:8000/api/v1/suggestions', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ app_name: app.name, bundle_id: bundleId })
      });

      if (suggestionsResponse.ok) {
        const suggestionsData = await suggestionsResponse.json();
        setSuggestions(suggestionsData.suggestions || []);
      }
    } catch (error) {
      console.error('Failed to fetch suggestions:', error);
    } finally {
      setIsFetchingSuggestions(false);
    }

    // Check and Create Plugin Logic
    try {
      // 1. Check if plugin exists
      const checkResponse = await fetch(`http://localhost:8000/api/v1/plugin/check/${encodeURIComponent(app.name)}`);
      if (checkResponse.ok) {
        const checkData = await checkResponse.json();
        if (!checkData.exists) {
          console.log(`Plugin for ${app.name} does not exist. Creating...`);
          // Show some loading indicator if possible, or just log for now
          // Ideally we'd have a "creating plugin..." state

          // 2. Create plugin
          const createResponse = await fetch('http://localhost:8000/api/v1/plugin/create', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ app_name: app.name })
          });

          if (createResponse.ok) {
            const createData = await createResponse.json();
            if (createData.success) {
              console.log(`✅ Plugin created for ${app.name} at ${createData.path}`);
            } else {
              console.error('Failed to create plugin:', createData);
            }
          } else {
            console.error('Failed to create plugin: API error');
          }
        } else {
          console.log(`ℹ️ Plugin for ${app.name} already exists.`);
        }
      }
    } catch (error) {
      console.error('Error checking/creating plugin:', error);
    }
  };

  // Handle General Selection
  const handleGeneralSelect = () => {
    setActionType('general');
    setSelectedApp(null); // Clear app selection if switching to general
    setAppSearchQuery('');
  };

  // Reset to Step 1
  const handleResetSelection = () => {
    setSelectedApp(null);
    if (actionType === 'general') {
      setActionType('application');
    }
    setAppSearchQuery('');
  };

  // Auto-resize textarea
  useEffect(() => {
    if (textareaRef.current) {
      textareaRef.current.style.height = 'auto';
      textareaRef.current.style.height = `${textareaRef.current.scrollHeight}px`;
    }
  }, [inputText]);

  // Continuous background rain
  useEffect(() => {
    const isWarpSpeed = pipelineStatus.isRunning;
    const spawnInterval = isWarpSpeed ? 70 : 540; // 30% faster spawning (was 100)

    const interval = setInterval(() => {
      // Increased density by ~20% (Interval 650ms -> 540ms)
      if (Math.random() > 0.7) return;

      const newParticle: Particle = {
        id: particleIdRef.current++,
        x: Math.random() * 100, // Random horizontal position (0-100%)
        y: -50,
        delay: 0,
        // Slower fall: Increased duration
        // Old: 8-15s
        // New: 12-20s
        // Warp Speed: 2-4s
        duration: isWarpSpeed ? (2 + Math.random() * 2) : (12 + Math.random() * 8),
        isWarp: isWarpSpeed
      };

      setBackgroundParticles(prev => [...prev, newParticle]);

      // Cleanup
      setTimeout(() => {
        setBackgroundParticles(prev => prev.filter(p => p.id !== newParticle.id));
      }, isWarpSpeed ? 4000 : 20000); // Cleanup faster in warp speed
    }, spawnInterval);

    return () => clearInterval(interval);
  }, [pipelineStatus.isRunning]);

  const handleMicClick = async () => {
    console.log('Mic button clicked');

    // Check if speech recognition is available
    const SpeechRecognition = (window as any).SpeechRecognition || (window as any).webkitSpeechRecognition;
    if (!SpeechRecognition) {
      console.error('Speech recognition not available in this browser');
      alert('Speech recognition is not supported in this browser.');
      return;
    }

    // Check microphone permissions first
    try {
      const stream = await navigator.mediaDevices.getUserMedia({ audio: true });
      console.log('✅ Microphone access granted');
      stream.getTracks().forEach(track => track.stop()); // Stop the test stream
    } catch (err) {
      console.error('❌ Microphone access denied:', err);
      alert('Microphone access is required. Please grant permission in your browser/system settings.');
      return;
    }

    if (isListening && recognitionRef.current) {
      console.log('Stopping recognition');
      recognitionRef.current.stop();
      setIsListening(false);
      return;
    }

    console.log('Creating speech recognition instance...');
    const recognition = new SpeechRecognition();
    recognitionRef.current = recognition;

    // Simpler configuration
    recognition.continuous = false; // Changed back to false for testing
    recognition.interimResults = false;
    recognition.lang = 'en-US';

    recognition.onstart = () => {
      console.log('✅ Speech recognition started successfully');
      setIsListening(true);
    };

    recognition.onresult = (event: any) => {
      console.log('📝 Got speech result:', event);
      const transcript = event.results[0][0].transcript;
      console.log('Transcript:', transcript);
      setInputText(prev => prev + transcript + ' ');
      setIsListening(false);
    };

    recognition.onerror = (event: any) => {
      console.error('❌ Speech recognition error:', event.error, event);
      let errorMessage = `Speech recognition error: ${event.error}`;

      if (event.error === 'network') {
        errorMessage = 'Network error: Cannot connect to speech recognition service. Please check your internet connection.';
      } else if (event.error === 'not-allowed') {
        errorMessage = 'Microphone permission denied. Please allow microphone access.';
      } else if (event.error === 'no-speech') {
        errorMessage = 'No speech detected. Please try again.';
      } else if (event.error === 'audio-capture') {
        errorMessage = 'No microphone found. Please connect a microphone.';
      }

      alert(errorMessage);
      setIsListening(false);
    };

    recognition.onend = () => {
      console.log('🛑 Speech recognition ended');
      setIsListening(false);
      recognitionRef.current = null;
    };

    try {
      console.log('Starting recognition...');
      recognition.start();
    } catch (error) {
      console.error('Failed to start recognition:', error);
      alert(`Failed to start speech recognition: ${error}`);
      setIsListening(false);
    }
  };

  // Determine if we are in the "Prompt" stage (Step 2)
  // Step 2 is active if:
  // 1. Repair Mode is ON (existing logic)
  // OR
  // 2. Action Creator: (Type is General) OR (Type is App AND App is Selected)
  const isPromptStage = repairMode || (actionType === 'general') || (actionType === 'application' && selectedApp !== null);

  // Update handleSend to handle new workflow
  const handleSend = async () => {
    if (inputText.trim()) {
      if (repairMode && onCloseRepair) {
        console.log('Repairing action:', selectedAction, 'with instruction:', inputText);
        onCloseRepair();
        setInputText('');
      } else if (isPromptStage) {
        // Handle Action Creation - Call Pipeline API
        const prompt = inputText.trim();
        const appName = selectedApp?.name || '';
        const name = actionName.trim() || 'NewAction'; // Default if empty

        setHasStarted(true);
        setInputText('');
        setActionName(''); // Reset action name
        setSuggestions([]); // Clear suggestions when action creation starts

        // Start pipeline with progress tracking
        setPipelineStatus({
          isRunning: true,
          stage: 'Checking plugin...',
          progress: 10,
          logs: [`Starting pipeline for ${appName}`]
        });

        try {
          console.log(`🚀 Starting pipeline for ${appName}: ${prompt} (Name: ${name})`);

          // Simulate progress stages
          setTimeout(() => {
            setPipelineStatus(prev => ({
              ...prev,
              stage: 'Generating code with AI...',
              progress: 30,
              logs: [...prev.logs, 'Plugin checked', 'Calling AI to generate code...']
            }));
          }, 500);

          const response = await fetch('http://localhost:8000/api/v1/plugin/pipeline', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({
              app_name: appName,
              description: prompt,
              action_name: name,
              bundle_id: selectedApp?.bundleId
            })
          });

          setPipelineStatus(prev => ({
            ...prev,
            stage: 'Building plugin...',
            progress: 60,
            logs: [...prev.logs, 'Code generated', 'Starting build...']
          }));

          if (response.ok) {
            const data = await response.json();
            if (data.success) {
              console.log('✅ Pipeline Success!', data);
              setPipelineStatus({
                isRunning: false,
                stage: 'Complete!',
                progress: 100,
                logs: [
                  ...pipelineStatus.logs,
                  `Build successful (${data.attempts} attempt${data.attempts > 1 ? 's' : ''})`,
                  `Action "${name}" created`,
                  'Plugin will reload in Loupedeck automatically'
                ]
              });

              // Reset workflow after success (short delay to show success state)
              setTimeout(() => {
                handleResetSelection();
                setHasStarted(false);
                setPipelineStatus({
                  isRunning: false,
                  stage: '',
                  progress: 0,
                  logs: []
                });
              }, 3000);
            } else {
              console.error('❌ Pipeline Failed:', data.logs);
              setPipelineStatus({
                isRunning: false,
                stage: 'Failed',
                progress: 100,
                logs: [...pipelineStatus.logs, 'Build failed', data.logs],
                error: `Failed after ${data.attempts} attempts`
              });
            }
          } else {
            console.error('❌ Pipeline API Error:', response.statusText);
            setPipelineStatus({
              isRunning: false,
              stage: 'Error',
              progress: 100,
              logs: [...pipelineStatus.logs, `API Error: ${response.statusText}`],
              error: response.statusText
            });
          }
        } catch (error) {
          console.error('❌ Pipeline Network Error:', error);
          setPipelineStatus({
            isRunning: false,
            stage: 'Error',
            progress: 100,
            logs: [...pipelineStatus.logs, `Network Error: ${error}`],
            error: String(error)
          });
        }
      }
    }
  };

  return (
    <div className="flex-1 h-screen bg-logi-dark flex flex-col relative overflow-hidden">
      {/* Background Ambient Glow */}
      <div className="absolute top-[-20%] right-[-10%] w-[600px] h-[600px] bg-logi-teal/5 rounded-full blur-[120px] pointer-events-none" />

      {/* Background Action Rain */}
      <div className="absolute inset-0 pointer-events-none overflow-hidden z-0">
        {backgroundParticles.map((particle) => {
          // ... (keep existing particle rendering) ...
          const icons = [
            <Code className={`w-8 h-8 ${particle.isWarp ? 'text-cyan-300 drop-shadow-[0_0_8px_rgba(103,232,249,0.8)]' : 'text-gray-100'}`} />,
            <Mail className={`w-8 h-8 ${particle.isWarp ? 'text-cyan-300 drop-shadow-[0_0_8px_rgba(103,232,249,0.8)]' : 'text-gray-100'}`} />,
            <Calendar className={`w-8 h-8 ${particle.isWarp ? 'text-cyan-300 drop-shadow-[0_0_8px_rgba(103,232,249,0.8)]' : 'text-gray-100'}`} />,
            <FileText className={`w-8 h-8 ${particle.isWarp ? 'text-cyan-300 drop-shadow-[0_0_8px_rgba(103,232,249,0.8)]' : 'text-gray-100'}`} />,
            <MessageSquare className={`w-8 h-8 ${particle.isWarp ? 'text-cyan-300 drop-shadow-[0_0_8px_rgba(103,232,249,0.8)]' : 'text-gray-100'}`} />,
            <Chrome className={`w-8 h-8 ${particle.isWarp ? 'text-cyan-300 drop-shadow-[0_0_8px_rgba(103,232,249,0.8)]' : 'text-gray-100'}`} />,
            <Terminal className={`w-8 h-8 ${particle.isWarp ? 'text-cyan-300 drop-shadow-[0_0_8px_rgba(103,232,249,0.8)]' : 'text-gray-100'}`} />,
            <Music className={`w-8 h-8 ${particle.isWarp ? 'text-cyan-300 drop-shadow-[0_0_8px_rgba(103,232,249,0.8)]' : 'text-gray-100'}`} />
          ];
          const randomIcon = icons[particle.id % icons.length];

          const shouldVanish = pipelineStatus.isRunning && !particle.isWarp;

          return (
            <div
              key={particle.id}
              className={`absolute w-20 h-20 rounded-full border border-dashed flex items-center justify-center backdrop-blur-[1px] transition-all duration-300 ${
                particle.isWarp 
                  ? 'border-cyan-400/80 bg-cyan-900/30' 
                  : 'border-gray-500/70 bg-logi-dark/50'
              } ${shouldVanish ? '!opacity-0 duration-100' : ''}`}
              style={{
                left: `${particle.x}%`,
                top: '-50px',
                animation: `${particle.isWarp ? 'fallDownWarp' : 'fallDown'} ${particle.duration}s linear forwards`,
                animationDelay: '0s',
                opacity: 0 // Animation handles opacity, but we ensure high visibility via colors
              }}
            >
              {randomIcon}
            </div>
          );
        })}
      </div>

      {/* Repair Mode Card Overlay */}
      <div
        className={`absolute top-0 left-0 right-0 z-30 flex justify-center transition-all duration-500 ease-out ${repairMode ? 'translate-y-8 opacity-100' : '-translate-y-full opacity-0'}`}
      >
        <div className="bg-logi-surface border border-white/10 rounded-2xl p-6 shadow-2xl max-w-lg w-full mx-4 relative overflow-hidden">
          <div className="absolute top-0 left-0 w-1 h-full bg-logi-teal" />
          <div className="flex justify-between items-start mb-2">
            <h3 className="text-lg font-semibold text-white">Repair Action</h3>
            <button
              onClick={onCloseRepair}
              className="text-logi-subtext hover:text-white transition-colors"
            >
              <span className="sr-only">Close</span>
              <svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round"><line x1="18" y1="6" x2="6" y2="18"></line><line x1="6" y1="6" x2="18" y2="18"></line></svg>
            </button>
          </div>
          <p className="text-logi-subtext mb-4">How do you want to change this action?</p>
          <div className="bg-white/5 rounded-lg p-3 border border-white/5 flex items-center gap-3">
            <div className="w-8 h-8 rounded bg-logi-teal/20 flex items-center justify-center text-logi-teal p-1.5">
              {selectedActionIcon || <Sparkles className="w-full h-full" />}
            </div>
            <span className="text-white font-medium text-sm truncate">{selectedAction}</span>
          </div>
        </div>
      </div>

      {/* Main Content */}
      <div className={`flex-1 flex flex-col w-full max-w-4xl mx-auto z-10 transition-all duration-500 p-8 ${hasStarted || isPromptStage ? 'justify-between' : 'justify-center items-center'}`}>

        {/* Step 1: Action Type Selection */}
        <div className={`w-full max-w-xl space-y-8 transition-all duration-500 ease-in-out absolute ${!hasStarted && !isPromptStage ? 'opacity-100 translate-y-0 relative pointer-events-auto' : 'opacity-0 -translate-y-10 pointer-events-none absolute'}`}>
            <div className="text-center mb-8">
              <h1 className="text-4xl font-bold text-white tracking-tight mb-2">
                What would you like to automate?
              </h1>
              <p className="text-logi-subtext">Choose the context for your new action.</p>
            </div>

            {/* Toggle / Selection */}
            <div className="flex flex-col gap-4">
              {/* Type Toggle */}
              <div className="flex bg-white/5 p-1 rounded-xl self-center">
                <button
                  onClick={() => { setActionType('application'); setAppSearchQuery(''); }}
                  className={`px-6 py-2 rounded-lg text-sm font-medium transition-all duration-300 ${actionType === 'application' ? 'bg-logi-teal text-white shadow-lg' : 'text-logi-subtext hover:text-white'}`}
                >
                  Application-wide action
                </button>
                <button
                  onClick={handleGeneralSelect}
                  className={`px-6 py-2 rounded-lg text-sm font-medium transition-all duration-300 ${actionType === 'general' ? 'bg-logi-teal text-white shadow-lg' : 'text-logi-subtext hover:text-white'}`}
                >
                  General action
                </button>
              </div>

              {/* Application Search (Only if Application type) */}
              <div className={`relative w-full max-w-md mx-auto transition-all duration-300 ${actionType === 'application' ? 'opacity-100 translate-y-0' : 'opacity-0 -translate-y-4 pointer-events-none absolute'}`}>
                  <div className="relative">
                    {isFetchingApps ? (
                      <Loader2 className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-logi-subtext animate-spin" />
                    ) : (
                      <Search className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-logi-subtext" />
                    )}
                    <input
                      type="text"
                      value={appSearchQuery}
                      onChange={(e) => setAppSearchQuery(e.target.value)}
                      placeholder={isFetchingApps ? "Loading apps..." : "Search for an application..."}
                      className="w-full bg-logi-surface border border-white/10 rounded-xl py-3 pl-10 pr-4 text-white placeholder:text-logi-subtext/50 focus:outline-none focus:border-logi-teal/50 transition-colors"
                    />
                  </div>

                  {/* App Dropdown */}
                  {showAppList && filteredApps.length > 0 && (
                    <div className="absolute top-full left-0 right-0 mt-2 bg-logi-surface/95 backdrop-blur-sm border border-white/10 rounded-xl shadow-2xl max-h-60 overflow-y-auto z-50 animate-in fade-in zoom-in-95 duration-200">
                      {filteredApps.map((app, index) => (
                        <button
                          key={app.path}
                          onClick={() => handleAppSelect(app)}
                          className={`w-full flex items-center gap-3 px-4 py-3 hover:bg-white/5 text-left transition-all duration-200 ${index !== filteredApps.length - 1 ? 'border-b border-white/5' : ''}`}
                        >
                          <div className="w-10 h-10 rounded-lg bg-white/10 flex items-center justify-center text-white shrink-0">
                            <span className="text-sm font-bold">{app.name.substring(0, 2).toUpperCase()}</span>
                          </div>
                          <div className="flex-1 min-w-0">
                            <p className="text-sm font-medium text-white truncate">{app.name}</p>
                          </div>
                        </button>
                      ))}
                    </div>
                  )}
                </div>
            </div>
          </div>

        {/* Chat History (Only when hasStarted AND !isPromptStage) */}
        {hasStarted && !isPromptStage && (
          <div className="flex-1 w-full overflow-y-auto scrollbar-hide pb-8 animate-fade-in">
            <div className="flex gap-4 mb-8">
              <div className="w-8 h-8 rounded-full bg-logi-teal flex items-center justify-center shrink-0">
                <Sparkles className="w-5 h-5 text-white" />
              </div>
              <div className="bg-logi-surface p-4 rounded-2xl rounded-tl-none max-w-lg">
                <p className="text-logi-subtext">I can help you set up that macro. What key combination would you like to bind it to?</p>
              </div>
            </div>
          </div>
        )}



        {/* Pipeline Progress UI */}
        <div className={`flex-1 w-full max-w-2xl mx-auto overflow-y-auto scrollbar-hide pb-8 transition-all duration-500 ${pipelineStatus.isRunning || pipelineStatus.stage === 'Complete!' || pipelineStatus.stage === 'Failed' || pipelineStatus.stage === 'Error' ? 'opacity-100 translate-y-0' : 'opacity-0 translate-y-10 pointer-events-none absolute'}`}>
            <div className="bg-logi-surface border border-white/10 rounded-2xl p-6 shadow-2xl">
              {/* Header */}
              <div className="flex items-center gap-3 mb-4">
                <div className={`w-10 h-10 rounded-full flex items-center justify-center ${pipelineStatus.stage === 'Complete!' ? 'bg-green-500/20 text-green-400' :
                  pipelineStatus.stage === 'Failed' || pipelineStatus.stage === 'Error' ? 'bg-red-500/20 text-red-400' :
                    'bg-logi-teal/20 text-logi-teal'
                  }`}>
                  {pipelineStatus.isRunning ? (
                    <Loader2 className="w-6 h-6 animate-spin" />
                  ) : pipelineStatus.stage === 'Complete!' ? (
                    <Check className="w-6 h-6" />
                  ) : (
                    <span className="text-2xl">⚠️</span>
                  )}
                </div>
                <div className="flex-1">
                  <h3 className="text-lg font-semibold text-white">{pipelineStatus.stage}</h3>
                  {pipelineStatus.error && (
                    <p className="text-sm text-red-400">{pipelineStatus.error}</p>
                  )}
                </div>
              </div>

              {/* Progress Bar */}
              <div className="mb-4">
                <div className="w-full bg-white/5 rounded-full h-2 overflow-hidden">
                  <div
                    className={`h-full transition-all duration-500 ${pipelineStatus.stage === 'Complete!' ? 'bg-green-500' :
                      pipelineStatus.stage === 'Failed' || pipelineStatus.stage === 'Error' ? 'bg-red-500' :
                        'bg-logi-teal'
                      }`}
                    style={{ width: `${pipelineStatus.progress}%` }}
                  />
                </div>
                <p className="text-xs text-logi-subtext mt-1 text-right">{pipelineStatus.progress}%</p>
              </div>

              {/* Logs */}
              <div className="bg-black/30 rounded-lg p-4 max-h-60 overflow-y-auto scrollbar-thin scrollbar-thumb-white/10 scrollbar-track-transparent">
                {pipelineStatus.logs.map((log, index) => (
                  <div key={index} className="text-sm text-logi-subtext font-mono mb-1">
                    <span className="text-logi-teal mr-2">›</span>
                    {log}
                  </div>
                ))}
              </div>
            </div>
          </div>

        {/* Spacer to push input down in prompt stage if no chat history */}
        {isPromptStage && !pipelineStatus.isRunning && <div className="flex-1" />}

        {/* Input Area (Step 2) */}
        {/* Visible if hasStarted OR isPromptStage */}
        <div className={`w-full max-w-3xl relative transition-all duration-500 ${(!hasStarted && !isPromptStage) || pipelineStatus.isRunning ? 'translate-y-20 opacity-0 pointer-events-none' : 'translate-y-0 opacity-100'}`}>

          {/* Selected Context Indicator (Above Input) */}
          {isPromptStage && !repairMode && (
            <div className="absolute -top-12 left-0 flex items-center gap-2 animate-fade-in">
              <button
                onClick={handleResetSelection}
                className="flex items-center gap-2 px-3 py-1.5 bg-white/5 hover:bg-white/10 rounded-lg text-xs font-medium text-logi-subtext hover:text-white transition-colors border border-white/5"
              >
                <span className="w-2 h-2 rounded-full bg-logi-teal" />
                {actionType === 'application' ? selectedApp?.name : 'General'}
                <span className="ml-1 opacity-50">×</span>
              </button>
            </div>
          )}

          <div className="relative group z-20">
            {/* Subtle glow instead of heavy gradient */}
            <div className={`absolute inset-0 bg-logi-teal/5 rounded-2xl blur-xl transition-opacity duration-500 ${isPromptStage ? 'opacity-100' : 'opacity-0 group-hover:opacity-100'}`} />

            <div className="flex flex-col gap-3 w-full">
              {/* Form Title (Only visible in prompt stage) */}
              {isPromptStage && !repairMode && (
                <div className="bg-logi-surface/50 border border-white/10 rounded-2xl p-6 shadow-2xl backdrop-blur-sm">
                  <h2 className="text-xl font-semibold text-white mb-4 flex items-center gap-2">
                    <Sparkles className="w-5 h-5 text-logi-teal" />
                    Create New Action
                  </h2>

                  {/* Suggestions Section */}
                  {suggestions.length > 0 && (
                    <div className="mb-6">
                      <label className="block text-sm font-medium text-logi-subtext mb-3">
                        <span className="inline-flex items-center gap-1.5">
                          <Sparkles className="w-4 h-4 text-logi-teal" />
                          Quick Ideas
                        </span>
                      </label>
                      <div className="grid grid-cols-1 gap-2">
                        {suggestions.slice(0, 3).map((suggestion, index) => (
                          <button
                            key={index}
                            onClick={() => {
                              setActionName(suggestion.name);
                              setInputText(suggestion.description);
                            }}
                            className="group flex items-start gap-3 p-3 bg-white/[0.02] hover:bg-white/[0.04] border border-white/5 hover:border-logi-teal/30 rounded-xl transition-all duration-200 text-left"
                          >
                            <div className="w-8 h-8 rounded-lg bg-logi-teal/10 flex items-center justify-center shrink-0 mt-0.5">
                              <Sparkles className="w-4 h-4 text-logi-teal" />
                            </div>
                            <div className="flex-1 min-w-0">
                              <div className="text-sm font-medium text-white group-hover:text-logi-teal transition-colors mb-0.5">
                                {suggestion.name}
                              </div>
                              <div className="text-xs text-logi-subtext line-clamp-2 leading-relaxed">
                                {suggestion.description}
                              </div>
                            </div>
                          </button>
                        ))}
                      </div>
                    </div>
                  )}

                  {/* Action Name Field */}
                  <div className="mb-4">
                    <label className="block text-sm font-medium text-logi-subtext mb-2">
                      Action Name <span className="text-red-400">*</span>
                    </label>
                    <input
                      type="text"
                      value={actionName}
                      onChange={(e) => setActionName(e.target.value)}
                      placeholder="e.g., Create New File, Save All, Open Terminal"
                      className="w-full bg-logi-dark/50 border border-white/10 rounded-xl py-3 px-4 text-white placeholder:text-logi-subtext/50 focus:outline-none focus:border-logi-teal/50 focus:ring-2 focus:ring-logi-teal/20 transition-all"
                    />
                  </div>

                  {/* Description Field */}
                  <div>
                    <label className="block text-sm font-medium text-logi-subtext mb-2">
                      Description <span className="text-red-400">*</span>
                    </label>
                    <div className="relative bg-logi-dark/50 border border-white/10 rounded-xl flex items-start p-3 shadow-lg">
                      {/* Mic Button (Inside) */}
                      <button
                        onClick={handleMicClick}
                        className={`
                          relative group w-10 h-10 rounded-xl flex items-center justify-center mr-3 mt-0.5
                          transition-all duration-300 shrink-0
                          ${isListening ? 'bg-logi-teal text-white' : 'bg-white/5 text-logi-subtext hover:bg-white/10 hover:text-white'}
                        `}
                      >
                        <Mic className="w-5 h-5" />
                      </button>

                      <textarea
                        ref={textareaRef}
                        value={inputText}
                        onChange={(e) => {
                          setInputText(e.target.value);
                        }}
                        onKeyDown={(e) => {
                          if (e.key === 'Enter' && !e.shiftKey) {
                            e.preventDefault();
                            handleSend();
                          }
                        }}
                        placeholder="Describe what this action should do... (e.g., Create a new file in the current directory)"
                        className="flex-1 bg-transparent border-none outline-none text-white text-base placeholder:text-logi-subtext/50 resize-none py-2 h-auto min-h-[80px] max-h-[200px] scrollbar-thin scrollbar-thumb-white/10 scrollbar-track-transparent leading-relaxed"
                        rows={3}
                        style={{ height: 'auto' }}
                      />
                    </div>
                  </div>

                  {/* Submit Button */}
                  <button
                    onClick={handleSend}
                    disabled={!actionName.trim() || !inputText.trim()}
                    className="w-full mt-4 py-3 rounded-xl bg-logi-teal text-white font-medium hover:bg-logi-teal/90 transition-all duration-300 flex items-center justify-center gap-2 disabled:opacity-50 disabled:cursor-not-allowed disabled:hover:bg-logi-teal"
                  >
                    <Sparkles className="w-5 h-5" />
                    Generate Action
                  </button>
                </div>
              )}

              {/* Original chat interface for repair mode */}
              {repairMode && (
                <div className="relative bg-logi-surface border border-white/10 rounded-2xl flex items-end p-3 shadow-2xl min-h-[56px]">
                  <button
                    onClick={handleMicClick}
                    className={`
                      relative group w-10 h-10 rounded-xl flex items-center justify-center mr-3 mb-0.5
                      transition-all duration-300 shrink-0
                      ${isListening ? 'bg-logi-teal text-white' : 'bg-white/5 text-logi-subtext hover:bg-white/10 hover:text-white'}
                    `}
                  >
                    <Mic className="w-5 h-5" />
                  </button>

                  <textarea
                    ref={textareaRef}
                    value={inputText}
                    onChange={(e) => {
                      setInputText(e.target.value);
                    }}
                    onKeyDown={(e) => {
                      if (e.key === 'Enter' && !e.shiftKey) {
                        e.preventDefault();
                        handleSend();
                      }
                    }}
                    placeholder="Tell me how do you want to change this shortcut."
                    className="flex-1 bg-transparent border-none outline-none text-white text-lg placeholder:text-logi-subtext/50 resize-none py-2 h-auto min-h-[44px] max-h-[200px] scrollbar-hide leading-relaxed text-ellipsis overflow-hidden whitespace-pre-wrap"
                    rows={1}
                    style={{ height: 'auto' }}
                  />

                  <button
                    onClick={handleSend}
                    className="p-2 rounded-xl bg-logi-teal text-white hover:bg-logi-teal/90 transition-all duration-300 ml-3 mb-0.5 shrink-0"
                  >
                    <Check className="w-5 h-5" />
                  </button>
                </div>
              )}
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default ChatInterface;
