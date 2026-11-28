import React, { useState } from 'react';
import './LoginPage.css';

export const LoginPage: React.FC = () => {
    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');
    const [rememberMe, setRememberMe] = useState(false);
    const [error, setError] = useState('');
    const [loading, setLoading] = useState(false);
    const [showPassword, setShowPassword] = useState(false);

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setError('');
        setLoading(true);
        try {
            const res = await fetch('/api/auth/login', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ email, password }),
            });
            if (!res.ok) throw new Error('Invalid credentials');
            const data = await res.json();
            localStorage.setItem('token', data.accessToken ?? data.token);
            if (rememberMe) {
                localStorage.setItem('rememberMe', 'true');
            }
            window.location.href = '/';
        } catch (err: any) {
            setError(err.message || 'Login failed');
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="auth-page-container">
            {/* Ambient Aura */}
            <div className="auth-ambient-aura"></div>

            {/* Header Bar */}
            <div className="auth-header-bar">
                <div className="auth-logo-wrap">
                    <svg width="24" height="24" viewBox="0 0 24 24" fill="none" xmlns="http://www.w3.org/2000/svg">
                        <circle cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="2" />
                        <path d="M12 7v5l3 1.5" stroke="currentColor" strokeWidth="2" strokeLinecap="round" />
                    </svg>
                    <span style={{ marginLeft: '0.5rem', fontSize: '1rem', fontWeight: 500 }}>Crystal</span>
                </div>
                <button className="auth-theme-toggle" aria-label="Toggle theme">
                    ✦
                </button>
            </div>

            {/* Main Content */}
            <div className="auth-split-content">
                {/* Left Section */}
                <div className="auth-left-section">
                    <div className="auth-headline-block">
                        <h1 className="auth-main-headline">
                            Login to your
                            <br />
                            <span className="auth-headline-gradient">Crystal Account</span>
                        </h1>
                        <p className="auth-tagline">Secure access to your digital workspace</p>
                    </div>
                    <a href="#" className="auth-learn-more-link">
                        Know more about Crystal
                        <span>→</span>
                    </a>
                    <a href="#" className="auth-learn-more-mobile">
                        Know more about Crystal →
                    </a>
                </div>

                {/* Right Section - Form */}
                <div className="auth-right-section">
                    <form onSubmit={handleSubmit} className="auth-clean-form">
                        {error && (
                            <div className="auth-alert-box">
                                <span>⚠</span>
                                {error}
                            </div>
                        )}

                        {/* Email Field */}
                        <div className="auth-form-group">
                            <label className="auth-form-label">Email</label>
                            <input
                                type="email"
                                value={email}
                                onChange={(e) => setEmail(e.target.value)}
                                placeholder="superadmin@organize.com"
                                className="auth-input-field"
                                required
                            />
                        </div>

                        {/* Password Field */}
                        <div className="auth-form-group">
                            <label className="auth-form-label">Password</label>
                            <div className="auth-password-wrapper">
                                <input
                                    type={showPassword ? 'text' : 'password'}
                                    value={password}
                                    onChange={(e) => setPassword(e.target.value)}
                                    placeholder="••••••••"
                                    className="auth-input-field auth-password-input"
                                    required
                                />
                                <button
                                    type="button"
                                    className="auth-password-toggle"
                                    onClick={() => setShowPassword(!showPassword)}
                                    aria-label={showPassword ? 'Hide password' : 'Show password'}
                                >
                                    {showPassword ? '👁️' : '👁️‍🗨️'}
                                </button>
                            </div>
                        </div>

                        {/* Options Row */}
                        <div className="auth-options-row">
                            <label className="auth-remember-label">
                                <input
                                    type="checkbox"
                                    checked={rememberMe}
                                    onChange={(e) => setRememberMe(e.target.checked)}
                                    className="auth-remember-checkbox"
                                />
                                Remember me
                            </label>
                            <a href="/forgot-password" className="auth-forgot-link">
                                Forgot password
                            </a>
                        </div>

                        {/* Submit Button */}
                        <button
                            type="submit"
                            disabled={loading}
                            className="auth-submit-btn"
                        >
                            {loading ? 'Signing in...' : 'Log in'}
                        </button>
                    </form>
                </div>
            </div>

            {/* Footer Bar */}
            <div className="auth-footer-bar">
                <div className="auth-footer-links">
                    <a href="/terms" className="auth-footer-link">Terms of Service</a>
                    <a href="/privacy" className="auth-footer-link">Privacy Policy</a>
                </div>
            </div>
        </div>
    );
};
