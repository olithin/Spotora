import { useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import { useAuth } from '../hooks';
import SoftButton from '../components/SoftButton';
import './AuthForm.css';

export default function RegisterPage() {
  const { register } = useAuth();
  const navigate = useNavigate();
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [confirmPassword, setConfirmPassword] = useState('');
  const [error, setError] = useState('');
  const [submitting, setSubmitting] = useState(false);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');

    if (password !== confirmPassword) {
      setError('Passwords do not match');
      return;
    }

    setSubmitting(true);
    try {
      await register({ email, password });
      navigate('/');
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Registration failed';
      setError(msg);
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <form className="auth-form" onSubmit={handleSubmit}>
      <h2 className="auth-form__title">Create Account</h2>
      <p className="auth-form__subtitle">Join Spotora to save favorites and interact with listings</p>

      {error && <p className="auth-form__error">{error}</p>}

      <label className="auth-form__label">
        Email
        <input
          type="email"
          className="neu-input auth-form__input"
          value={email}
          onChange={(e) => setEmail(e.target.value)}
          required
          data-testid="register-email-input"
          autoComplete="email"
        />
      </label>

      <label className="auth-form__label">
        Password
        <input
          type="password"
          className="neu-input auth-form__input"
          value={password}
          onChange={(e) => setPassword(e.target.value)}
          required
          data-testid="register-password-input"
          autoComplete="new-password"
        />
      </label>

      <label className="auth-form__label">
        Confirm Password
        <input
          type="password"
          className="neu-input auth-form__input"
          value={confirmPassword}
          onChange={(e) => setConfirmPassword(e.target.value)}
          required
          data-testid="register-confirm-password-input"
          autoComplete="new-password"
        />
      </label>

      <SoftButton
        type="submit"
        variant="primary"
        size="lg"
        disabled={submitting}
        data-testid="register-submit-button"
      >
        {submitting ? 'Creating account...' : 'Create Account'}
      </SoftButton>

      <p className="auth-form__footer">
        Already have an account? <Link to="/login">Sign In</Link>
      </p>
    </form>
  );
}
