import { useState } from 'react'
import './App.css'
import ReservationPage from './pages/ReservationPage'  // 파일 상단에 추가

// 사이드 메뉴 정의
const MENU_ITEMS = [
  { id: 'reservation', label: '예약/접수 조회' },
  { id: 'patient',     label: '수진자 관리' },
  { id: 'result',      label: '검진 결과 조회' },
  { id: 'stats',       label: '통계' },
]

export default function App() {
  const [currentMenu, setCurrentMenu] = useState('reservation')

  return (
    <div style={styles.root}>
      {/* 상단 헤더 */}
      <header style={styles.header}>
        <span style={styles.headerTitle}>하나로의료재단 관리자</span>
        <span style={styles.headerUser}>관리자 홍길동</span>
      </header>

      <div style={styles.body}>
        {/* 좌측 사이드 메뉴 */}
        <aside style={styles.sidebar}>
          <div style={styles.sidebarTitle}>검진센터 관리</div>
          {MENU_ITEMS.map(item => (
            <div
              key={item.id}
              style={{
                ...styles.menuItem,
                ...(currentMenu === item.id ? styles.menuItemActive : {})
              }}
              onClick={() => setCurrentMenu(item.id)}
            >
              {item.label}
            </div>
          ))}
        </aside>

        {/* 우측 콘텐츠 영역 */}
        <main style={styles.content}>
          <PageContent menu={currentMenu} />
        </main>
      </div>
    </div>
  )
}

// 메뉴별 페이지 컴포넌트 — 지금은 플레이스홀더
function PageContent({ menu }) {
  const titles = {
    reservation: '예약/접수 조회',
    patient:     '수진자 관리',
    result:      '검진 결과 조회',
    stats:       '통계',
  }
  return (
    <div>
      <h2 style={styles.pageTitle}>{titles[menu]}</h2>
      {menu === 'reservation' && <ReservationPage />}
      {menu !== 'reservation' && (
        <div style={styles.placeholder}>{titles[menu]} 화면 준비 중</div>
      )}
    </div>
  )
}

// 인라인 스타일 — 퍼블리셔 CSS 붙이기 전 임시
const styles = {
  root: {
    display: 'flex', flexDirection: 'column',
    height: '100vh', fontFamily: 'Malgun Gothic, sans-serif',
    fontSize: '13px', color: '#333',
  },
  header: {
    height: '50px', background: '#1a3c6e', color: '#fff',
    display: 'flex', alignItems: 'center',
    justifyContent: 'space-between', padding: '0 20px',
    flexShrink: 0,
  },
  headerTitle: { fontSize: '15px', fontWeight: 'bold' },
  headerUser:  { fontSize: '12px', opacity: 0.8 },
  body: { display: 'flex', flex: 1, overflow: 'hidden' },
  sidebar: {
    width: '180px', background: '#f4f6f8',
    borderRight: '1px solid #ddd',
    padding: '12px 0', flexShrink: 0,
  },
  sidebarTitle: {
    fontSize: '14px', color: '#888', fontWeight: 'bold',
    padding: '6px 16px 10px', textTransform: 'uppercase',
    letterSpacing: '0.05em',
  },
  menuItem: {
    padding: '9px 14px', cursor: 'pointer',
    borderLeft: '3px solid transparent',
    color: '#555', transition: 'all 0.15s',
  },
  menuItemActive: {
    background: '#e8f0fe', color: '#1a3c6e',
    borderLeft: '3px solid #1a3c6e', fontWeight: 'bold',
  },
  content: { flex: 1, padding: '20px', overflowY: 'auto', background: '#fff' },
  pageTitle: { fontSize: '16px', fontWeight: 'bold', marginBottom: '16px', color: '#1a3c6e' },
  placeholder: {
    border: '1px dashed #ccc', borderRadius: '6px',
    padding: '40px', textAlign: 'center', color: '#aaa',
  },
}