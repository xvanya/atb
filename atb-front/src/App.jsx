import './App.css'
import {Routes, Route, Router} from "react-router-dom";
import Home from "./components/Home/Home.jsx"

export default function App() {
    return (
        <Router>
            <Routes>
                <Route path="/" element={<Home />} />
            </Routes>
        </Router>
    );
}
