import Modal from "./Modal";

export default function StageModal({ open, onClose, onPick }) {
  if (!open) return null;
  return (
    <Modal
      title="Seleccione la etapa"
      onClose={onClose}
      footer={null}
    >
      <div style={{display:"flex", gap:10, justifyContent:"center"}}>
        <button className="btn ghost" onClick={() => onPick(1)}>DESARME</button>
        <button className="btn ghost" onClick={() => onPick(2)}>ARMADO</button>
      </div>
    </Modal>
  );
}
