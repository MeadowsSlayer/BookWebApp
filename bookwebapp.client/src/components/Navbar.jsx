import { Link } from 'react-router'
import { useState } from 'react'
import "../css/Navbar.css"

function Navbar() {
    const [searchQuery, setSearchQuery] = useState("");

    const handleSearch = () => { };

    return (
        <nav className="navbar">
            <div className="navbar-left">
                <div className="navbar-brand">
                    <Link to="/">Book App</Link>
                </div>
                <div className="navbar-links">
                    <Link to="/" className="navbar-link">Home</Link>
                    <Link to="/my_books" className="navbar-link">My Books</Link>
                </div>
                <form onSubmit={handleSearch} className="search-form">
                    <input
                        type="text"
                        placeholder="Search books"
                        className="search-bar"
                        value={searchQuery}
                        onChange={(e) => setSearchQuery(e.target.value)}
                    />
                    <button type="submit" className="search-button">Search</button>
                </form>
            </div>
            <div className="navbar-sign-in-links">
                <Link to="/sign_in" className="navbar-link">Sign In</Link>
            </div>
        </nav>
    );
}

export default Navbar;