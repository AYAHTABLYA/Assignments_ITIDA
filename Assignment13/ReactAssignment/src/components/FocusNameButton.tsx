import React from "react";

interface FocusNameButtonProps {
  onFocus: () => void;
}

const FocusNameButton: React.FC<FocusNameButtonProps> = ({ onFocus }) => {
  console.log("FocusNameButton rendered");
  return (
    <button type="button" className="secondary" onClick={onFocus}>
      Focus Name
    </button>
  );
};

export default React.memo(FocusNameButton);
