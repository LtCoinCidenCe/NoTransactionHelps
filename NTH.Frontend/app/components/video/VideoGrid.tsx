import { useContext, useEffect, useState } from "react";
import { isVideoInfo, type VideoInfo } from "~/types";
import VideoCard from "./VideoCard";
import JWTContext from "../provider/JWTContext";
import ErrorContext from "../provider/ErrorContext";
import AuthorContext from "../provider/AuthorContext";
import SVGNTHIcons from "~/tools/SVGNTHIcons";

const VideoGrid: React.FC = () => {
  const errorContext = useContext(ErrorContext);
  const { jwt } = useContext(JWTContext);
  const { authors } = useContext(AuthorContext);
  const [videos, setVideos] = useState<VideoInfo[]>([]);
  const [filter, setFilter] = useState('');
  useEffect(() => {
    const fetchData = async () => {
      const workStartedURL = `${import.meta.env.VITE_BACKEND_HOST}/api/Video/AllVideos`;
      const response = await fetch(workStartedURL, { method: "GET", headers: { "Authorization": `Bearer ${jwt}` } });
      if (!response.ok) {
        errorContext(`${response.status}`);
        return;
      }
      const allVideos = await response.json();
      if (!Array.isArray(allVideos)) {
        errorContext("/api/Video/WorkStarted is not array");
        return;
      }
      console.debug(allVideos);
      if (!allVideos.every(video => isVideoInfo(video))) {
        errorContext("/api/Video/WorkStarted doesn't have valid items");
        return;
      }
      setVideos(allVideos);
    }
    fetchData();
    return;
  }, []); // useEffect

  if (videos.length === 0)
    return <p style={{ color: "#cccccc" }}>Loading Game...</p>;

  let filteredVideos = videos;

  if (filter.length > 0) {
    const filteredAuthor = filter.length === 0 ? authors : authors.filter(x => x.name.includes(filter));
    filteredVideos = videos.filter(x => filteredAuthor.findIndex(y => y.id === x.authorID) !== -1)
  }

  return (
    <div>
      <form className="px-15 relative my-6" onSubmit={e => e.preventDefault()}>
        <svg xmlns={SVGNTHIcons.xmlns} viewBox={SVGNTHIcons.IconParams[0].viewBox}
          className="absolute px-2 py-2 h-full inset-y-0 left-0">
          <path fill="#c0c0c0" d={SVGNTHIcons.IconParams[0].pathD} />
        </svg>
        <input
          type="text"
          placeholder="搜索用户..."
          value={filter}
          onChange={(e) => setFilter(e.target.value)}
          className="pl-10 pr-4 py-2 w-full border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent"
        />
      </form>
      <div id="videoGrid" className="my-8
        px-15 lg:px-0
        grid justify-center gap-6
        grid-cols-1 lg:grid-cols-[repeat(3,auto)] 2xl:grid-cols-[repeat(4,auto)]">
        {filteredVideos.map((video) => (
          <VideoCard key={video.id} video={video} />
        ))}
      </div>
    </div>
  );
}

export default VideoGrid;
