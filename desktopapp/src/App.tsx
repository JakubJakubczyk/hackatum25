import ChatInterface from './components/ChatInterface';
import RecentActions from './components/RecentActions';

function App() {
  return (
    <div className="flex h-screen bg-logi-dark text-logi-text font-sans selection:bg-logi-teal/30 overflow-hidden">
      <div className="flex-[2] relative">
        <ChatInterface />
      </div>
      <div className="flex-[1] min-w-[300px]">
        <RecentActions />
      </div>
    </div>
  );
}

export default App;
