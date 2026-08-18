import { useEffect, useState } from "react";
import { FaBell, FaComments } from "react-icons/fa";
import { Link } from "react-router-dom";
import { useAuth } from "../../context/AuthContext";

import { getUnreadChatCount } from "../../api/chatApi";
import { getUnreadNotificationCount } from "../../api/notificationApi";

export default function Navbar() {

    const { user } = useAuth();

    const [chatCount, setChatCount] = useState(0);
    const [notificationCount, setNotificationCount] = useState(0);

    useEffect(() => {
        loadCounts();

        const timer = setInterval(loadCounts, 5000);

        return () => clearInterval(timer);

    }, []);

    async function loadCounts() {

        try {

            const unreadChats =
                await getUnreadChatCount();

            const unreadNotifications =
                await getUnreadNotificationCount();

            setChatCount(unreadChats);

            setNotificationCount(unreadNotifications);

        }
        catch (err) {

            console.log(err);

        }

    }

    return (

        <header className="h-16 bg-white shadow flex items-center justify-between px-6">

            <h1 className="text-2xl font-bold text-blue-600">
                Pulse
            </h1>

            <input
                type="text"
                placeholder="Search..."
                className="border rounded-lg px-4 py-2 w-96"
            />

            <div className="flex items-center gap-6">

                <Link
                    to="/notifications"
                    className="relative"
                >
                    <FaBell
                        size={22}
                        className={
                            notificationCount > 0
                                ? "text-blue-600"
                                : "text-gray-600"
                        }
                    />

                    {notificationCount > 0 && (

                        <span
                            className="absolute -top-2 -right-2 bg-red-600 text-white rounded-full w-5 h-5 text-xs flex items-center justify-center"
                        >
                            {notificationCount}
                        </span>

                    )}

                </Link>

                <Link
                    to="/chat"
                    className="relative"
                >
                    <FaComments
                        size={22}
                        className={
                            chatCount > 0
                                ? "text-blue-600"
                                : "text-gray-600"
                        }
                    />

                    {chatCount > 0 && (

                        <span
                            className="absolute -top-2 -right-2 bg-red-600 text-white rounded-full w-5 h-5 text-xs flex items-center justify-center"
                        >
                            {chatCount}
                        </span>

                    )}

                </Link>

              <Link
    to={`/profile/${user?.userId}`}
    className="flex items-center gap-3 hover:opacity-80 transition"
>
    <img
        src={
            user?.profileImageUrl ??
            `https://ui-avatars.com/api/?name=${user?.firstName}`
        }
        className="w-10 h-10 rounded-full object-cover"
        alt="Profile"
    />

    <div className="text-right">
        <div className="font-semibold">
            {user?.firstName}
        </div>

        <div className="text-sm text-gray-500">
            @{user?.username}
        </div>
    </div>
</Link>

            </div>

        </header>
    );
}