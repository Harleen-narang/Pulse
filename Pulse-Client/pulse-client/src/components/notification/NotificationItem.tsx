import { Notification } from "../../types/Notification";

interface Props {
    notification: Notification;
    onRead: () => void;
}

export default function NotificationItem({
    notification,
    onRead
}: Props) {

    return (

        <div
            onClick={onRead}
            className={`flex items-center gap-4 p-4 border-b cursor-pointer hover:bg-gray-100 ${
                notification.isRead
                    ? ""
                    : "bg-blue-50"
            }`}
        >

            <img
                src={
                    notification.senderProfileImageUrl ??
                    "https://ui-avatars.com/api/?name=" +
                    notification.senderUsername
                }
                className="w-12 h-12 rounded-full object-cover"
            />

            <div className="flex-1">

                <div>

                    <b>{notification.senderUsername}</b>

                    {" "}

                    {notification.message}

                </div>

                <div className="text-sm text-gray-500">

                    {new Date(notification.createdAt)
                        .toLocaleString()}

                </div>

            </div>

            {!notification.isRead && (

                <div className="w-3 h-3 rounded-full bg-blue-600"/>

            )}

        </div>

    );
}