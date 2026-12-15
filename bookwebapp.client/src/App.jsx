import './App.css';
import Home from './pages/Home'
import NewBook from './pages/NewBook'
import { Routes, Route } from 'react-router'

function App() {
    return (
        <main className="main-content">
            <Routes>
                <Route path="/" element={<Home />}/>
                <Route path="/NewBook" element={<NewBook />}/>
            </Routes>
        </main>
    );
}

export default App;