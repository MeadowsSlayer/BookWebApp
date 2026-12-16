import './App.css';
import Home from './pages/Home'
import MyBooks from './pages/MyBooks';
import NewBook from './pages/NewBook'
import { Routes, Route } from 'react-router'
import SignIn from './pages/SignIn';
import Navbar from './components/Navbar';

function App() {
    return (
        <div>
            <Navbar />
            <main className="main-content">
                <Routes>
                    <Route path="/" element={<Home />}/>
                    <Route path="/new_book" element={<NewBook />} />
                    <Route path="/my_books" element={<MyBooks />} />
                    <Route path="/sign_in" element={<SignIn />} />
                </Routes>
            </main>
        </div >
    );
}

export default App;