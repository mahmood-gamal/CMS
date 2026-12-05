import { NavLink, Outlet } from 'react-router'

export function RootLayout() {
    return (
        <div className="layout">
            <header className="layout__header">
                <span className="layout__brand">CMS Admin</span>
                <nav className="layout__nav" aria-label="Main">
                    <NavLink to="/" end>
                        Home
                    </NavLink>
                </nav>
            </header>
            <main className="layout__main">
                <Outlet />
            </main>
        </div>
    )
}
