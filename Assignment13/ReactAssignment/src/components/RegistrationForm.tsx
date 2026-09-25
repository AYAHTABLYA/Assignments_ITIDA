import React, { useState, useRef, useEffect, useCallback } from "react";
import type { UserFormData, FormErrors, User } from "../types";
import { validateUserForm } from "../validation/validation";
import { useUser } from "./../context/UserContext";
import FocusNameButton from "./FocusNameButton";

const EMPTY_FORM: UserFormData = {
  fullName: "",
  email: "",
  password: "",
  confirmPassword: "",
  age: "",
};

interface RegistrationFormProps {
  onSuccess: () => void;
}

const RegistrationForm: React.FC<RegistrationFormProps> = ({ onSuccess }) => {
  const { setUser, user } = useUser();

  const [formData, setFormData] = useState<UserFormData>(
    user
      ? {
          fullName: user.fullName,
          email: user.email,
          password: user.password,
          confirmPassword: user.password,
          age: String(user.age),
        }
      : EMPTY_FORM,
  );
  const [errors, setErrors] = useState<FormErrors>({});

  const nameInputRef = useRef<HTMLInputElement>(null);

  useEffect(() => {
    nameInputRef.current?.focus();
  }, []);

  const handleFocusName = useCallback(() => {
    nameInputRef.current?.focus();
  }, []);

  const handleChange =
    (field: keyof UserFormData) => (e: React.ChangeEvent<HTMLInputElement>) => {
      setFormData((prev) => ({ ...prev, [field]: e.target.value }));
    };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    console.log("submit clicked", formData);
    const validationErrors = validateUserForm(formData);
    setErrors(validationErrors);
    console.log("validation result", validationErrors);
    if (Object.keys(validationErrors).length > 0) {
      return;
    }

    const newUser: User = {
      fullName: formData.fullName.trim(),
      email: formData.email.trim(),
      password: formData.password,
      age: Number(formData.age),
    };

    localStorage.setItem("user-profile-manager:user", JSON.stringify(newUser));
    setUser(newUser);
    onSuccess();
  };

  return (
    <div className="container">
      <h2>{user ? "Edit Profile" : "Create your profile"}</h2>
      <form onSubmit={handleSubmit} noValidate>
        <div className="field">
          <label htmlFor="fullName">Full Name</label>
          <input
            id="fullName"
            ref={nameInputRef}
            className={errors.fullName ? "invalid" : ""}
            value={formData.fullName}
            onChange={handleChange("fullName")}
          />
          {errors.fullName && <div className="error">{errors.fullName}</div>}
        </div>

        <div className="field">
          <label htmlFor="email">Email</label>
          <input
            id="email"
            type="email"
            className={errors.email ? "invalid" : ""}
            value={formData.email}
            onChange={handleChange("email")}
          />
          {errors.email && <div className="error">{errors.email}</div>}
        </div>

        <div className="field">
          <label htmlFor="password">Password</label>
          <input
            id="password"
            type="password"
            className={errors.password ? "invalid" : ""}
            value={formData.password}
            onChange={handleChange("password")}
          />
          {errors.password && <div className="error">{errors.password}</div>}
        </div>

        <div className="field">
          <label htmlFor="confirmPassword">Confirm Password</label>
          <input
            id="confirmPassword"
            type="password"
            className={errors.confirmPassword ? "invalid" : ""}
            value={formData.confirmPassword}
            onChange={handleChange("confirmPassword")}
          />
          {errors.confirmPassword && (
            <div className="error">{errors.confirmPassword}</div>
          )}
        </div>

        <div className="field">
          <label htmlFor="age">Age</label>
          <input
            id="age"
            type="number"
            className={errors.age ? "invalid" : ""}
            value={formData.age}
            onChange={handleChange("age")}
          />
          {errors.age && <div className="error">{errors.age}</div>}
        </div>

        <div className="actions">
          <button type="submit" className="primary">
            {user ? "Save Changes" : "Register"}
          </button>
          <FocusNameButton onFocus={handleFocusName} />
        </div>
      </form>
    </div>
  );
};

export default RegistrationForm;
