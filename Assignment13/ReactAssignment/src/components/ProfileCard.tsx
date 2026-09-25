import React from "react";
import { useUser } from "./../context/UserContext";

interface ProfileCardProps {
  onEdit: () => void;
  onLoggedOut: () => void;
}

const ProfileCard: React.FC<ProfileCardProps> = ({ onEdit, onLoggedOut }) => {
  const { user, logout } = useUser();

  if (!user) {
    return null;
  }

  const handleLogout = () => {
    logout();
    localStorage.removeItem("user-profile-manager:user");
    onLoggedOut();
  };

  return (
    <div className="container profile-card">
      <h2>Your Profile</h2>
      <p>
        <strong>Full Name:</strong> {user.fullName}
      </p>
      <p>
        <strong>Email:</strong> {user.email}
      </p>
      <p>
        <strong>Age:</strong> {user.age}
      </p>

      <div className="actions">
        <button className="primary" onClick={onEdit}>
          Edit
        </button>
        <button className="danger" onClick={handleLogout}>
          Logout
        </button>
      </div>
    </div>
  );
};

export default ProfileCard;
