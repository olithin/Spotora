import { useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import { useAuth } from '../hooks';
import SoftButton from '../components/SoftButton';
import './AuthForm.css';

export default function LoginPage() {
  const { login } = useAuth();
  const navigate = useNavigate();
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const [submitting, setSubmitting] = useState(false);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setSubmitting(true);
    try {
      await login({ email, password });
      navigate('/');
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Login failed';
      setError(msg);
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <form className="auth-form" onSubmit={handleSubmit}>
      <h2 className="auth-form__title">Sign In</h2>
      <p className="auth-form__subtitle">Welcome back to Spotora</p>

      {error && <p className="auth-form__error">{error}</p>}

      <label className="auth-form__label">
        Email
        <input
          type="email"
          className="neu-input auth-form__input"
          value={email}
          onChange={(e) => setEmail(e.target.value)}
          required
          data-testid="login-email-input"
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
          data-testid="login-password-input"
          autoComplete="current-password"
        />
      </label>

      <SoftButton
        type="submit"
        variant="primary"
        size="lg"
        disabled={submitting}
        data-testid="login-submit-button"
      >
        {submitting ? 'Signing in...' : 'Sign In'}
      </SoftButton>

      <p className="auth-form__footer">
        Don't have an account? <Link to="/register">Register</Link>
      </p>
    </form>
  );
}
