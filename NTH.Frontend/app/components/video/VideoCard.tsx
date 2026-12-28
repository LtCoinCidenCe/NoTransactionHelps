import React from "react";
import type { VideoInfo } from "~/types";

interface VideoCardProps {
  video: VideoInfo;
}

const VideoCard: React.FC<VideoCardProps> = ({ video }) => {
  const formatDate = (date: Date) => {
    return new Date(date).toLocaleDateString("zh-CN");
  };

  return (
    <div className="flex flex-row lg:flex-col h-50 lg:w-80 lg:h-100 border border-gray-300 dark:border-gray-700 rounded-lg dark:bg-gray-800 hover:bg-gray-100 dark:hover:bg-gray-700 transition-colors duration-200">
      <div className="self-center shrink-0">
        <img src={`${import.meta.env.VITE_BACKEND_HOST}/api/Video/Thumbnail/${video.thumbnailGUID}`}
          alt={`${video.title} 的缩略图`}
          className="h-40 lg:w-full lg:h-full object-contain" />
      </div>

      {/* fucking min-w-0 才能包住文本 */}
      <div className="min-w-0 flex flex-col shrink p-4 space-y-0">
        <h3 className="font-bold text-lg truncate" title={video.title}>
          {video.title}
        </h3>
        <p className="text-gray-600 dark:text-gray-300 line-clamp-2 text-sm" title={video.introduction}>
          {video.introduction}
        </p>

        <div className="text-sm mt-2">
          {video.niconicoID && (
            <a
              href={`https://www.nicovideo.jp/watch/${video.niconicoID}`}
              target="_blank"
              rel="noopener noreferrer"
              className="text-purple-500 hover:underline"
            >
              {video.niconicoID}
            </a>
          )}
        </div>

        {/* 其他信息：网格布局展示多列信息 */}
        <div className="grid grid-cols-2 gap-2 text-xs text-gray-500 dark:text-gray-400 mt-2">
          <div>上传日期：{formatDate(video.uploadDate)}</div>
          <div>作者ID：{video.authorID}</div>
          <div>翻译状态：{video.statusTranslation}</div>
          <div>脚本状态：{video.statusScripting}</div>
          <div>硬字幕状态：{video.statusHardSubbing}</div>
          <div>授权状态：{video.authorizedPerVideo ? "已授权" : "未授权"}</div>
        </div>
      </div>
    </div>
  );
};

export default VideoCard;
