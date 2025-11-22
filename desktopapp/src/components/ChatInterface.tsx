import React, { useState, useEffect } from 'react';
import { Mic, Send, Sparkles } from 'lucide-react';

interface Particle {
  id: number;
  x: number;
  y: number;
  delay: number;
  duration: number;
}

const ChatInterface = () => {
  const [isListening, setIsListening] = useState(false);
  const [inputText, setInputText] = useState('');
  const [hasStarted, setHasStarted] = useState(false);
  const recognitionRef = React.useRef<any>(null);
  const [typingParticles, setTypingParticles] = useState<Particle[]>([]);
  const [micParticles, setMicParticles] = useState<Particle[]>([]);
  const lastTypeTimeRef = React.useRef<number>(0);
  const particleIdRef = React.useRef<number>(0);

  // Generate typing particles
  const generateTypingParticle = () => {
    const now = Date.now();
    const timeSinceLastType = now - lastTypeTimeRef.current;
    lastTypeTimeRef.current = now;

    // More particles for faster typing
    const particleCount = timeSinceLastType < 100 ? 3 : timeSinceLastType < 200 ? 2 : 1;

    const newParticles: Particle[] = [];
    for (let i = 0; i < particleCount; i++) {
      newParticles.push({
        id: particleIdRef.current++,
        x: Math.random() * 600 - 300, // Spread across full width (-300px to +300px)
        y: -50, // Start above
        delay: i * 0.05,
        duration: 0.8 + Math.random() * 0.4
      });
    }

    setTypingParticles(prev => [...prev, ...newParticles]);

    // Clean up old particles
    setTimeout(() => {
      setTypingParticles(prev => prev.filter(p => !newParticles.find(np => np.id === p.id)));
    }, 1500);
  };

  // Generate microphone particles
  useEffect(() => {
    if (!isListening) return;

    const interval = setInterval(() => {
      const newParticle: Particle = {
        id: particleIdRef.current++,
        x: (Math.random() - 0.5) * 200, // Random position around mic
        y: (Math.random() - 0.5) * 200,
        delay: 0,
        duration: 1 + Math.random() * 0.5
      };

      setMicParticles(prev => [...prev, newParticle]);

      setTimeout(() => {
        setMicParticles(prev => prev.filter(p => p.id !== newParticle.id));
      }, 1600);
    }, 150);

    return () => clearInterval(interval);
  }, [isListening]);

  const handleInputChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setInputText(e.target.value);
    generateTypingParticle();
  };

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

  const handleSend = () => {
    if (inputText.trim()) {
      setHasStarted(true);
      setInputText('');
    }
  };

  return (
    <div className="flex-1 h-screen bg-logi-dark flex flex-col relative overflow-hidden">
      {/* Draggable Titlebar removed */}
      {/* Background Ambient Glow */}
      <div className="absolute top-[-20%] right-[-10%] w-[600px] h-[600px] bg-logi-teal/5 rounded-full blur-[120px] pointer-events-none" />
      
      {/* Main Content */}
      <div className="flex-1 flex flex-col items-center justify-center p-8 max-w-4xl mx-auto w-full z-10">
        {!hasStarted ? (
          <div className="flex flex-col items-center gap-12 animate-fade-in">
            <div className="text-center space-y-4">
              <h1 className="text-5xl font-bold text-white tracking-tight">
                What do you want to automate today?
              </h1>
              <p className="text-logi-subtext text-lg">
                Create powerful actions for your favourite apps.
              </p>
            </div>

            {/* Mic Button */}
            <button 
              onClick={handleMicClick}
              className={`
                relative group w-24 h-24 rounded-full flex items-center justify-center
                transition-all duration-500 ease-out
                ${isListening ? 'bg-logi-teal shadow-[0_0_40px_rgba(0,184,252,0.4)] scale-110' : 'bg-logi-surface hover:bg-logi-surface/80'}
              `}
            >
              {/* Microphone particles */}
              {micParticles.map((particle) => (
                <div
                  key={particle.id}
                  className="absolute w-12 h-12 rounded-full border-2 border-dashed border-logi-teal pointer-events-none"
                  style={{
                    left: `calc(50% + ${particle.x}px)`,
                    top: `calc(50% + ${particle.y}px)`,
                    animation: `floatToCenter ${particle.duration}s ease-out forwards`,
                    opacity: 0
                  }}
                />
              ))}
              
              {isListening && (
                <div className="absolute inset-0 rounded-full border-2 border-white/20 animate-ping" />
              )}
              <Mic className={`w-10 h-10 transition-colors ${isListening ? 'text-white' : 'text-logi-teal'}`} />
            </button>
          </div>
        ) : (
          <div className="flex-1 w-full flex flex-col justify-end pb-8">
             {/* Placeholder for chat history */}
             <div className="flex gap-4 mb-8">
                <div className="w-8 h-8 rounded-full bg-logi-teal flex items-center justify-center">
                    <Sparkles className="w-5 h-5 text-white" />
                </div>
                <div className="bg-logi-surface p-4 rounded-2xl rounded-tl-none max-w-lg">
                    <p className="text-logi-subtext">I can help you set up that macro. What key combination would you like to bind it to?</p>
                </div>
             </div>
          </div>
        )}
      </div>

      {/* Input Area */}
      <div className="w-full max-w-3xl mx-auto mb-12 px-6 relative">
        {/* Typing particles - positioned above input */}
        <div className="absolute inset-0 pointer-events-none z-10" style={{ top: '-100px', height: '200px' }}>
          {typingParticles.map((particle) => (
            <div
              key={particle.id}
              className="absolute w-8 h-8 rounded-full border-2 border-dashed border-logi-teal"
              style={{
                left: `calc(50% + ${particle.x}px)`,
                top: '0',
                animation: `fallDown ${particle.duration}s ease-in forwards`,
                animationDelay: `${particle.delay}s`,
                opacity: 0
              }}
            />
          ))}
        </div>
        
        <div className="relative group z-20">
          <div className="absolute inset-0 bg-gradient-to-r from-logi-teal/20 to-purple-500/20 rounded-2xl blur opacity-0 group-hover:opacity-100 transition-opacity duration-500" />
          <div className="relative bg-logi-surface border border-white/10 rounded-2xl flex items-center p-2 shadow-2xl">
            <input
              type="text"
              value={inputText}
              onChange={handleInputChange}
              onKeyDown={(e) => e.key === 'Enter' && handleSend()}
              placeholder="What do we want to automate today?"
              className="flex-1 bg-transparent border-none outline-none text-white px-4 py-3 text-lg placeholder:text-logi-subtext/50"
            />
            <button 
              onClick={handleSend}
              className="p-3 rounded-xl bg-white/5 hover:bg-logi-teal hover:text-white text-logi-subtext transition-all duration-300"
            >
              <Send className="w-5 h-5" />
            </button>
          </div>
        </div>
      </div>
    </div>
  );
};

export default ChatInterface;
