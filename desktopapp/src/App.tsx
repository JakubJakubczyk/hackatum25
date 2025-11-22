import { useState } from 'react';
import ChatInterface from './components/ChatInterface';
import RecentActions from './components/RecentActions';

function App() {
  const [repairMode, setRepairMode] = useState(false);
  const [selectedAction, setSelectedAction] = useState<string | null>(null);
  const [selectedActionIcon, setSelectedActionIcon] = useState<React.ReactNode | null>(null);

  const handleRepair = (actionName: string, icon: React.ReactNode) => {
    setSelectedAction(actionName);
    setSelectedActionIcon(icon);
    setRepairMode(true);
  };

  const handleCloseRepair = () => {
    setRepairMode(false);
    setSelectedAction(null);
    setSelectedActionIcon(null);
  };

  return (
    <div className="flex h-screen bg-logi-dark text-logi-text font-sans selection:bg-logi-teal/30 overflow-hidden">
      <div className="flex-[2] relative">
        <ChatInterface 
          repairMode={repairMode} 
          selectedAction={selectedAction}
          selectedActionIcon={selectedActionIcon}
          onCloseRepair={handleCloseRepair}
        />
      </div>
      <div className="flex-[1] min-w-[300px]">
        <RecentActions onRepair={handleRepair} />
      </div>
    </div>
  );
}

export default App;
