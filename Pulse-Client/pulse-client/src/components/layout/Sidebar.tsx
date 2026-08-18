import { NavLink } from "react-router-dom";
import { useNavigate } from "react-router-dom";
import { useEffect, useState } from "react";
import { getUnreadChatCount } from "../../api/chatApi";
import { getUnreadNotificationCount } from "../../api/notificationApi";
import {
    FaHome,
    FaSearch,
    FaPlusSquare,
    FaBell,
    FaComments,
    FaUser,
    FaSignOutAlt
} from "react-icons/fa";

import { useAuth } from "../../context/AuthContext";

export default function Sidebar() {

    const { logout } = useAuth();
    const navigate = useNavigate();
const [chatCount, setChatCount] = useState(0);
const [notificationCount, setNotificationCount] = useState(0);
const [refreshKey, setRefreshKey] = useState(0);
useEffect(() => {

    loadCounts();

    const timer = setInterval(loadCounts, 5000);

    return () => clearInterval(timer);

}, [refreshKey]);
function openNotifications() {

    navigate("/notifications");

    setNotificationCount(0);

    setRefreshKey(prev => prev + 1);

}

function openMessages() {

    navigate("/chat");

    setChatCount(0);

    setRefreshKey(prev => prev + 1);

}
async function loadCounts() {

    try {

        const chats = await getUnreadChatCount();
        const notifications = await getUnreadNotificationCount();

        setChatCount(chats);
        setNotificationCount(notifications);

    }
    catch (err) {

        console.log(err);

    }

}

    return (
        <aside className="w-64 h-[calc(100vh-64px)] bg-white shadow-md">

            <div className="p-5 font-bold text-2xl border-b">
                Pulse
            </div>

            <nav className="p-4 space-y-2">

                <NavLink
                    to="/home"
                    className="flex items-center gap-3 p-3 rounded hover:bg-gray-100"
                >
                    <FaHome />
                    Home
                </NavLink>

                <NavLink
                    to="/search"
                    className="flex items-center gap-3 p-3 rounded hover:bg-gray-100"
                >
                    <FaSearch />
                    Search
                </NavLink>

                <NavLink
                    to="/create-post"
                    className="flex items-center gap-3 p-3 rounded hover:bg-gray-100"
                >
                    <FaPlusSquare />
                    Create Post
                </NavLink>

             <NavLink
    to="/notifications"
      onClick={() => {
        setNotificationCount(0);
        setRefreshKey(prev => prev + 1);
    }}
    className="flex items-center justify-between p-3 rounded hover:bg-gray-100"
>

    <div className="flex items-center gap-3">
        <FaBell />
        Notifications
    </div>

    {notificationCount > 0 && (

        <span className="bg-red-500 text-white rounded-full min-w-[22px] h-[22px] flex items-center justify-center text-xs font-semibold">
            {notificationCount}
        </span>

    )}

</NavLink>
<NavLink
    to="/chat"
     onClick={() => {
        setChatCount(0);
        setRefreshKey(prev => prev + 1);
    }}
    className="flex items-center justify-between p-3 rounded hover:bg-gray-100"
>

    <div className="flex items-center gap-3">
        <FaComments />
        Messages
    </div>

    {chatCount > 0 && (

        <span className="bg-blue-600 text-white rounded-full min-w-[22px] h-[22px] flex items-center justify-center text-xs font-semibold">
            {chatCount}
        </span>

    )}

</NavLink>

              

                <button
                   onClick={() => {
    logout();
    navigate("/");
}}
                    className="flex items-center gap-3 p-3 rounded hover:bg-red-100 text-red-600 w-full text-left"
                >
                    <FaSignOutAlt />
                    Logout
                </button>

            </nav>

        </aside>
    );
}