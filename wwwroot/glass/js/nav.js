(() => {
  const pages = [
    { view: "home", label: "Tổng quan", url: "/" },
    { view: "home", label: "Reports", url: "/Reports" },
    { view: "sales", label: "Công việc", url: "/Tasks" },
    { view: "sales", label: "Thêm công việc", url: "/Tasks/Create" },
    { view: "catalog", label: "Dự án", url: "/Projects" },
    { view: "catalog", label: "Thêm dự án", url: "/Projects/Create" },
  ];

  let path = location.pathname.toLowerCase();

  function matches(url) {
    const u = url.toLowerCase();
    if (u === "/") return path === "/" || path.startsWith("/home");
    return path === u || path.startsWith(u + "/");
  }

  const current = pages
    .filter((p) => matches(p.url))
    .sort((a, b) => b.url.length - a.url.length)[0];

  const workspace = document.getElementById("workspace");

  let syncing = false;
  //Lắng nghe sự kiện viewchange và chuyển trang
  workspace.addEventListener("viewchange", (event) => {
    console.log("Đã lắng nghe sự kiện viewchange");
    if (syncing) return;
    const { view, subview } = event.detail;
    const target = pages.find((p) => p.view === view && p.label === subview);
    if (target.url !== path) location.href = target.url;
  });

  //Sau khi chuyển trang thì các nút trên dock và submenu cũng phải sáng tương ứng
  if (current) {
    syncing = true;
    GlassNavigation.navigate(current.view, current.label);
    syncing = false;
  }
})();
